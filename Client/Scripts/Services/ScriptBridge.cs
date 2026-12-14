using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Artefacts.Models;
using Client.Artefacts.Services;
using Client.Scripts.Models;
using Client.Sessions.Models;
using Client.Sessions.Services;
using Client.Tasks.Services;
using NLua;

namespace Client.Scripts.Services;

public sealed class ScriptBridge(ICommandRegistry commands, ScriptModel script, IScriptConsole console, CrystalService crystal, IOutputTypeRegistry outputTypes)
{
    private Lua _lua = null!;
    private LuaFunction _consoleFactory = null!;
    private LuaFunction _dispatchTaskFactory = null!;
    private readonly List<string> _registeredOutputs = [];

    public void Log(string message)
        => console.Write($"[{Path.GetFileName(script.Path)}] {message}");

    public string ScriptResource()
        => Path.GetDirectoryName(script.Path)!;

    public string PathCombine(LuaTable parts)
    {
        var segments = new List<string>();
        for (var i = 1; parts[i] is string s; i++)
            segments.Add(s);
        return Path.Combine(segments.ToArray());
    }

    public byte[] ArgsPack(LuaTable spec)
    {
        using var packer = new BufferPacker();

        for (var i = 1; spec[i] is { } entry; i++)
        {
            if (entry is not LuaTable row)
                throw new ArgumentException($"args_pack: entry {i} must be a table of {{ type, value }}");

            if (row[1] is not string kindName)
                throw new ArgumentException($"args_pack: entry {i} is missing a type");

            if (!Enum.TryParse<PackKind>(kindName, ignoreCase: true, out var kind))
                throw new ArgumentException($"args_pack: entry {i} has unknown type '{kindName}'");

            packer.Put(kind, row[2]);
        }

        return packer.ToArray();
    }

    public LuaTable DispatchTask(ICommandContext ctx, int commandId, byte[]? data, LuaFunction? callback)
    {
        var results = (LuaTable)_lua.DoString("return {}")[0];
        var index = 1;

        var enumerable = ctx.ExecuteTask(ctx.BeaconId, (uint)commandId, data);
        var enumerator = enumerable.GetAsyncEnumerator();

        try
        {
            while (Task.Run(() => enumerator.MoveNextAsync().AsTask()).GetAwaiter().GetResult())
            {
                var ev = enumerator.Current;

                if (callback is not null)
                {
                    var evTable = (LuaTable)_lua.DoString("return {}")[0];
                    evTable["task_id"] = (double)ev.TaskId;
                    evTable["command_id"] = (double)ev.CommandId;
                    evTable["status"] = ev.Status.ToString().ToLowerInvariant();
                    evTable["output"] = ev.Output;

                    callback.Call(evTable);
                }

                var row = (LuaTable)_lua.DoString("return {}")[0];
                row["task_id"] = (double)ev.TaskId;
                row["command_id"] = (double)ev.CommandId;
                row["status"] = ev.Status.ToString().ToLowerInvariant();
                row["output"] = ev.Output;

                results[index++] = row;
            }
        }
        finally
        {
            Task.Run(() => enumerator.DisposeAsync().AsTask()).GetAwaiter().GetResult();
        }

        return results;
    }

    public LuaTable CrystalSubmit(LuaTable spec)
    {
        var request = new CrystalRequest();

        if (spec["action"] is string action)
            request.Action = action;

        if (spec["spec"] is string s)
            request.Parameters.Spec = s;

        if (spec["arch"] is string arch)
            request.Parameters.Arch = arch;

        if (spec["yara"] is bool yara)
            request.Yara = yara;

        if (spec["config"] is LuaTable configTable)
        {
            var configs = new List<string>();
            for (var i = 1; configTable[i] is string c; i++)
                configs.Add(c);
            request.Config = configs.ToArray();
        }

        if (spec["env"] is LuaTable envTable)
        {
            foreach (var key in envTable.Keys)
            {
                if (key is not string k)
                    continue;

                switch (envTable[key])
                {
                    case string v:
                        request.Environment[k] = v;
                        break;
                    case byte[] b:
                        request.Environment[k] = Convert.ToHexStringLower(b);
                        break;
                }
            }
        }

        CrystalResponse? response;

        try
        {
            response = Task.Run(() => crystal.Submit(request)).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Log($"crystal.build error: {ex.Message}");

            var err = (LuaTable)_lua.DoString("return {}")[0];
            err["success"] = false;
            err["message"] = ex.Message;
            return err;
        }

        var result = (LuaTable)_lua.DoString("return {}")[0];

        if (response is null)
        {
            result["success"] = false;
            result["message"] = "no response";
            return result;
        }

        result["success"] = response.Success;
        result["message"] = response.Message;
        result["context"] = response.Context;
        result["output"] = response.RawOutput;
        result["yara"] = response.Yara;

        return result;
    }

    public void RegisterOutput(LuaTable spec)
    {
        if (spec["name"] is not string name)
            throw new ArgumentException("register_output: 'name' is required");

        var extension = spec["extension"] as string;
        var callback = spec["callback"] as LuaFunction;

        Func<OutputTypeContext, byte[]?>? wrapped = null;

        if (callback is not null)
        {
            wrapped = ctx =>
            {
                var table = (LuaTable)_lua.DoString("return {}")[0];
                table["coff"] = ctx.Coff;
                table["arch"] = ctx.Arch;

                var envTable = (LuaTable)_lua.DoString("return {}")[0];

                foreach (var kv in ctx.Environment)
                    envTable[kv.Key] = kv.Value;

                table["env"] = envTable;

                var results = callback.Call(table);
                return results is [byte[] bytes, ..] ? bytes : null;
            };
        }

        outputTypes.Add(name, extension, wrapped);
        _registeredOutputs.Add(name);
    }

    public void UnregisterOutput(string name)
    {
        outputTypes.Remove(name);
        _registeredOutputs.Remove(name);
    }

    internal void Detach()
    {
        foreach (var name in _registeredOutputs)
            outputTypes.Remove(name);

        _registeredOutputs.Clear();
    }

    public void RegisterCommand(LuaTable spec)
    {
        if (spec["alias"] is not string alias)
            throw new ArgumentException("register_command: 'alias' is required");

        if (spec["callback"] is not LuaFunction callback)
            throw new ArgumentException("register_command: 'callback' is required");

        var name = spec["name"] as string ?? alias;
        var description = spec["description"] as string ?? string.Empty;
        var usages = ParseUsages(spec);

        commands.Register(new CommandModel
        {
            Name = name,
            Alias = alias,
            Description = description,
            Usages = usages,
            Callback = (args, ctx) =>
            {
                var table = (LuaTable)_lua.DoString("return {}")[0];

                for (var i = 0; i < args.Length; i++)
                    table[i + 1] = args[i];

                var dispatchFn = (LuaFunction)_dispatchTaskFactory.Call(this, ctx)[0];
                var output = (LuaTable)_consoleFactory.Call(ctx, dispatchFn)[0];

                try
                {
                    callback.Call(table, output);
                }
                catch (Exception ex)
                {
                    Log($"callback error: {ex.Message}");
                }

                return Task.CompletedTask;
            }
        }, script);
    }

    private static List<CommandUsage> ParseUsages(LuaTable spec)
    {
        if (spec["args"] is LuaTable args)
            return [new CommandUsage { Arguments = ParseArguments(args) }];

        return [];
    }

    private static List<CommandArgument> ParseArguments(LuaTable? args)
    {
        var result = new List<CommandArgument>();

        if (args is null)
            return result;

        for (var i = 1; args[i] is { } entry; i++)
        {
            switch (entry)
            {
                case string shorthand:
                {
                    var optional = shorthand.EndsWith('?');
                    
                    result.Add(new CommandArgument
                    {
                        Name = optional ? shorthand[..^1] : shorthand,
                        Optional = optional
                    });
                    
                    break;
                }

                case LuaTable arg:
                {
                    if (arg["name"] is not string argName)
                        throw new ArgumentException("register_command: argument 'name' is required");

                    result.Add(new CommandArgument
                    {
                        Name = argName,
                        Optional = arg["optional"] is true
                    });
                    
                    break;
                }

                default:
                    throw new ArgumentException($"register_command: argument {i} must be a string or table");
            }
        }

        return result;
    }

    internal void Attach(Lua lua)
    {
        _lua = lua;
        lua.NewTable("crystal");
        lua.RegisterFunction("crystal.log", this, typeof(ScriptBridge).GetMethod(nameof(Log))!);
        lua.RegisterFunction("crystal.register_command", this, typeof(ScriptBridge).GetMethod(nameof(RegisterCommand))!);
        lua.RegisterFunction("crystal.args_pack", this, typeof(ScriptBridge).GetMethod(nameof(ArgsPack))!);
        lua.RegisterFunction("crystal.dispatch_task", this, typeof(ScriptBridge).GetMethod(nameof(DispatchTask))!);
        lua.RegisterFunction("crystal.build", this, typeof(ScriptBridge).GetMethod(nameof(CrystalSubmit))!);
        lua.RegisterFunction("crystal.script_resource", this, typeof(ScriptBridge).GetMethod(nameof(ScriptResource))!);
        lua.RegisterFunction("crystal.path_combine", this, typeof(ScriptBridge).GetMethod(nameof(PathCombine))!);
        lua.RegisterFunction("crystal.register_output", this, typeof(ScriptBridge).GetMethod(nameof(RegisterOutput))!);
        lua.RegisterFunction("crystal.unregister_output", this, typeof(ScriptBridge).GetMethod(nameof(UnregisterOutput))!);

        _dispatchTaskFactory = (LuaFunction)lua.DoString(
            """
            return function(bridge, ctx)
                return function(_, command_id, data, callback)
                    return bridge:DispatchTask(ctx, command_id, data, callback)
                end
            end
            """)[0];

        _consoleFactory = (LuaFunction)lua.DoString(
            """
            return function(sink, dispatch_fn)
                return {
                    text           = function(_, s) sink:Text(s)          end,
                    image          = function(_, p) sink:Image(p)         end,
                    beacon_info    = function(_, s) sink:BeaconInfo(s)    end,
                    beacon_warn    = function(_, s) sink:BeaconWarn(s)    end,
                    beacon_success = function(_, s) sink:BeaconSuccess(s) end,
                    beacon_error   = function(_, s) sink:BeaconError(s)   end,
                    dispatch_task  = dispatch_fn,
                }
            end
            """)[0];
    }
}
