using Client.Core;

namespace Client.Tasks.ViewModels;

public enum BeaconSeverity
{
    Info,
    Warn,
    Success,
    Error
}

public sealed class BeaconOutputViewModel(BeaconSeverity severity, string text) : ViewModel
{
    public BeaconSeverity Severity { get; } = severity;
    public string Text { get; } = text;

    public string Prefix => Severity switch
    {
        BeaconSeverity.Info    => "[*] ",
        BeaconSeverity.Warn    => "[!] ",
        BeaconSeverity.Success => "[+] ",
        BeaconSeverity.Error   => "[x] ",
        _                      => ""
    };
}
