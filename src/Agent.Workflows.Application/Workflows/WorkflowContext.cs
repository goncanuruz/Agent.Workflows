using System.Collections.Concurrent;

namespace Agent.Workflows.Application.Workflows;

public class WorkflowContext
{
    private readonly ConcurrentDictionary<string, object> _data = new();

    public void Set<T>(string key, T value) where T : notnull
    {
        _data[key] = value;
    }

    public T? Get<T>(string key)
    {
        if (_data.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        return default;
    }

    public bool TryGet<T>(string key, out T? value)
    {
        if (_data.TryGetValue(key, out var obj) && obj is T typedValue)
        {
            value = typedValue;
            return true;
        }
        value = default;
        return false;
    }

    public bool Contains(string key)
    {
        return _data.ContainsKey(key);
    }

    public void Remove(string key)
    {
        _data.TryRemove(key, out _);
    }

    public IReadOnlyDictionary<string, object> GetAll()
    {
        return _data;
    }
}
