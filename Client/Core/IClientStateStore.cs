namespace Client.Core;

public interface IClientStateStore
{
    ClientState Current { get; }
    void Load();
    void Save();
}
