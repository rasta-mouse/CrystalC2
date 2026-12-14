namespace Client.Sessions.Services;

public interface ICommandOutput
{
    void Text(string text);
    void Image(string path);
    void BeaconInfo(string text);
    void BeaconWarn(string text);
    void BeaconSuccess(string text);
    void BeaconError(string text);
}
