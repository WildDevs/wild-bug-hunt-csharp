using System.Collections.Concurrent;

namespace WildBugHunt.Cache;

public sealed class ValueCache
{
    private readonly Func<string, Task<object>> _loader;
    private readonly ConcurrentDictionary<string, object> _values = new();
    private readonly ConcurrentDictionary<string, Task<object>> _pending = new();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private int _loads;

    public ValueCache(Func<string, Task<object>> loader)
    {
        _loader = loader;
    }

    public async Task<object> GetAsync(string key)
    {
        if (_values.TryGetValue(key, out object? value))
        {
            return value;
        }

        Task<object> task;
        await _gate.WaitAsync();
        try
        {
            if (_values.TryGetValue(key, out value))
            {
                return value;
            }

            if (!_pending.TryGetValue(key, out task!))
            {
                _loads++;
                task = LoadAsync(key);
                _pending[key] = task;
            }
        }
        finally
        {
            _gate.Release();
        }

        return await task;
    }

    private async Task<object> LoadAsync(string key)
    {
        try
        {
            object loaded = await _loader(key);
            _values[key] = loaded;
            return loaded;
        }
        finally
        {
            _pending.TryRemove(key, out _);
        }
    }

    public int Loads => _loads;
}
