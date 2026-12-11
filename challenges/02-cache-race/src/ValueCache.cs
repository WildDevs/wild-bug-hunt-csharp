namespace WildBugHunt.Cache;

public sealed class ValueCache
{
    private readonly Func<string, Task<object>> _loader;
    private readonly Dictionary<string, object> _values = new();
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

        _loads++;
        object loaded = await _loader(key);
        _values[key] = loaded;
        return loaded;
    }

    public int Loads => _loads;
}
