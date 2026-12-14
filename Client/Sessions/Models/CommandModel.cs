using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Client.Sessions.Services;

namespace Client.Sessions.Models;

public sealed class CommandModel
{
    public uint CommandId { get; set; }
    public string Name { get; set; }
    public string Alias { get; set; }
    public string Description { get; set; }
    public List<CommandUsage> Usages { get; set; } = [];

    public string Usage
    {
        get
        {
            var sb = new StringBuilder();

            if (Usages.Count > 0)
            {
                foreach (var usage in Usages)
                {
                    sb.Append(Alias);
                    sb.Append(' ');
                    sb.Append(usage.Usage);
                    sb.Append(Environment.NewLine);
                }
            }
            else
            {
                sb.Append(Alias);
            }

            return sb.ToString().TrimEnd(Environment.NewLine.ToCharArray());
        }
    }
    
    public Func<string[], ICommandContext, Task> Callback { get; set; }
}

public sealed class CommandUsage
{
    public List<CommandArgument> Arguments { get; set; } = [];

    public string Usage
    {
        get
        {
            var sb = new StringBuilder();

            foreach (var arg in Arguments)
            {
                sb.Append(arg.Optional ? '[' : '<');
                sb.Append(arg.Name);
                sb.Append(arg.Optional ? ']' : '>');
                sb.Append(' ');
            }
            
            return sb.ToString().TrimEnd();
        }
    }
}

public sealed class CommandArgument
{
    public string Name { get; set; }
    public bool Optional { get; set; }
}
