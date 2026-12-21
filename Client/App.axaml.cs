using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform;
using Client.Connect.ViewModels;
using Client.Core;
using Client.Listeners.Services;
using Client.Listeners.ViewModels;
using Client.Main.ViewModels;
using Client.Main.Views;
using Client.Artefacts.Services;
using Client.Artefacts.ViewModels;
using Client.Mcp;
using Client.Scripts.Services;
using Client.Scripts.ViewModels;
using Client.Sessions.Models;
using Client.Sessions.Services;
using Client.Sessions.ViewModels;
using Client.Tasks.Services;
using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Client;

public sealed class App : Application
{
    public override void Initialize()
        => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var connectVm = new ConnectViewModel();
            var connectWindow = new Window
            {
                Content = connectVm,
                DataContext = connectVm,
                Title = "Connect to Server",
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                CanResize = false,
                MinWidth = 350,
                Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://CrystalC2/Assets/avalonia-logo.ico")))
            };

            ConnectResult? connectResult = null;
            connectVm.CloseRequested += r =>
            {
                connectResult = r;
                connectWindow.Close();
            };

            connectWindow.Closed += (_, _) =>
            {
                if (connectResult is null)
                {
                    desktop.TryShutdown();
                    return;
                }

                InitializeApp(desktop, connectResult);
            };

            desktop.MainWindow = connectWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void InitializeApp(IClassicDesktopStyleApplicationLifetime desktop, ConnectResult connection)
    {
        var sc = new ServiceCollection();
        sc.AddSingleton<MainWindowViewModel>();
        sc.AddSingleton<ListenersViewModel>();
        sc.AddSingleton<ScriptsViewModel>();
        sc.AddSingleton<ArtefactsViewModel>();
        sc.AddSingleton<GenerateArtefactViewModel>();
        sc.AddSingleton<SessionsViewModel>();
        sc.AddTransient<InteractViewModel>();

        sc.AddSingleton<ICommandRegistry, CommandRegistry>();
        sc.AddSingleton<IScriptConsole, ScriptConsole>();
        sc.AddSingleton<IOutputTypeRegistry, OutputTypeRegistry>();
        sc.AddSingleton<IScriptService, ScriptService>();
        sc.AddSingleton<IClientStateStore, ClientStateStore>();

        var channel = GrpcChannel.ForAddress($"http://{connection.Host}:{connection.Port}");
        var invoker = channel.Intercept(metadata =>
        {
            metadata.Add("Authorization", connection.User);
            return metadata;
        });

        var ls = new ListenerService(invoker);
        _ = ls.StreamEvents();

        var afs = new ArtefactService(invoker);
        _ = afs.StreamEvents();

        var ss = new SessionService(invoker);
        _ = ss.StreamEvents();

        var ts = new TaskService(invoker);

        var cpl = new CrystalService();
        cpl.Run();

        sc.AddSingleton(cpl);
        sc.AddSingleton(ls);
        sc.AddSingleton(afs);
        sc.AddSingleton(ss);
        sc.AddSingleton(ts);

        sc.AddSingleton<IDialogService, DialogService>();

        var sp = sc.BuildServiceProvider();

        SeedBuiltInCommands(sp.GetRequiredService<ICommandRegistry>());

        var mcp = new CrystalMcpServer();
        _ = mcp.StartAsync(ss, ls, ts, cpl, sp.GetRequiredService<ICommandRegistry>());

        var store = sp.GetRequiredService<IClientStateStore>();
        store.Load();

        var scriptService = sp.GetRequiredService<IScriptService>();
        var failedRestores = new List<string>();

        foreach (var script in store.Current.Scripts)
        {
            if (!scriptService.Load(script.Path))
                failedRestores.Add(script.Path);
        }

        var mainVm = sp.GetRequiredService<MainWindowViewModel>();

        var mainWindow = new MainWindow
        {
            DataContext = mainVm,
        };

        ApplyWindowPlacement(mainWindow, store.Current.Window);

        if (store.Current.SelectedMenu is { } header)
        {
            var match = mainVm.MenuItems.FirstOrDefault(m => m.Header == header);
            if (match is not null)
                mainVm.SelectedMenu = match;
        }

        desktop.MainWindow = mainWindow;
        mainWindow.Show();

        if (failedRestores.Count > 0)
        {
            mainWindow.Opened += async (_, _) =>
                await ShowRestoreFailuresAsync(mainWindow, failedRestores);
        }

        var stopping = false;

        desktop.ShutdownRequested += async (_, e) =>
        {
            if (stopping)
                return;

            stopping = true;
            e.Cancel = true;

            await mcp.DisposeAsync();
            await cpl.Stop();

            store.Current.Scripts = scriptService.Scripts
                .Select(s => new ScriptState(s.Path))
                .Concat(failedRestores.Select(p => new ScriptState(p)))
                .ToList();

            store.Current.SelectedMenu = mainVm.SelectedMenu?.Header;
            store.Current.Window = SnapshotWindow(mainWindow, store.Current.Window);

            store.Save();

            desktop.TryShutdown();
        };
    }

    private static Task ShowRestoreFailuresAsync(Window owner, IReadOnlyCollection<string> paths)
    {
        var body = new TextBlock
        {
            Text = "The following scripts failed to load:\n\n" + string.Join("\n", paths),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(16, 16, 16, 8),
        };

        var ok = new Button
        {
            Content = "OK",
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(16, 0, 16, 16),
            MinWidth = 80,
        };

        var panel = new StackPanel { Children = { body, ok } };

        var dialog = new Window
        {
            Title = "Could not restore some scripts",
            Content = panel,
            SizeToContent = SizeToContent.WidthAndHeight,
            MaxWidth = 520,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false,
        };

        ok.Click += (_, _) => dialog.Close();

        return dialog.ShowDialog(owner);
    }

    private static void ApplyWindowPlacement(Window window, WindowPlacement? p)
    {
        if (p is null)
            return;

        if (p.Width is { } w) window.Width = w;
        if (p.Height is { } h) window.Height = h;

        if (p is { X: { } x, Y: { } y })
        {
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Position = new PixelPoint(x, y);
        }

        if (p.Maximized)
            window.WindowState = WindowState.Maximized;
    }

    private static WindowPlacement SnapshotWindow(Window window, WindowPlacement? previous)
    {
        var maximized = window.WindowState == WindowState.Maximized;

        if (maximized)
        {
            return previous is null
                ? new WindowPlacement(null, null, null, null, Maximized: true)
                : previous with { Maximized = true };
        }

        return new WindowPlacement(
            Width: window.Width,
            Height: window.Height,
            X: window.Position.X,
            Y: window.Position.Y,
            Maximized: false);
    }

    private static void SeedBuiltInCommands(ICommandRegistry registry)
    {
        registry.Register(new CommandModel
        {
            CommandId = 0,
            Name = "Help",
            Alias = "help",
            Description = "Get command help",
            Callback = (args, ctx) =>
            {
                if (args.Length == 1)
                {
                    // get the specific command
                    var alias = args[0];
                    var cmd = registry.Commands.FirstOrDefault(c => c.Alias == alias);
                    if (cmd is null)
                    {
                        ctx.BeaconError($"Unknown command: {alias}");
                    }
                    else
                    {
                        ctx.Text($"Name: {cmd.Name}");
                        ctx.Text($"Alias: {cmd.Alias}");
                        ctx.Text($"Description: {cmd.Description}");
                        ctx.Text($"Usage: {cmd.Usage}");
                    }
                }
                else
                {
                    // list all commands
                    foreach (var cmd in registry.Commands)
                        ctx.Text($"{cmd.Alias} : {cmd.Description}");
                }

                return Task.CompletedTask;
            }
        });
        registry.Register(new CommandModel
        {
            CommandId = CommandCallbacks.ExitCommandId,
            Name = "Exit",
            Alias = "exit",
            Description = "Exit this session",
            Callback = CommandCallbacks.ExitCallback
        });
        
        registry.Register(new CommandModel
        {
            CommandId = CommandCallbacks.SleepCommandId,
            Name = "Sleep",
            Alias = "sleep",
            Description = "Change the sleep interval (seconds) and optional jitter percentage",
            Usages =
            [
                new CommandUsage
                {
                    Arguments =
                    [
                        new CommandArgument { Name = "seconds", Optional = false },
                        new CommandArgument { Name = "jitter_%", Optional = true }
                    ]
                }
            ],
            Callback = CommandCallbacks.SleepCallback
        });
    }
}
