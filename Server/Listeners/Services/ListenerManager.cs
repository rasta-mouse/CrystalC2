namespace Server.Listeners.Services;

public sealed class ListenerManager
{
    private readonly List<ListenerInstance> _instances = [];

    public void Add(ListenerInstance listener)
    {
        lock (_instances)
        {
            _instances.Add(listener);
        }
    }

    public ListenerInstance? GetById(uint id)
    {
        lock (_instances)
        {
            return _instances.SingleOrDefault(l => l.Id == id);
        }
    }

    public ListenerInstance? GetByPort(uint port)
    {
        lock (_instances)
        {
            return _instances.SingleOrDefault(l => l.BindPort == port);
        }
    }

    public ListenerInstance[] List()
    {
        lock (_instances)
        {
            return _instances.ToArray();
        }
    }

    public void Remove(ListenerInstance listener)
    {
        lock (_instances)
        {
            _instances.Remove(listener);
        }
    }
}
