namespace WildBugHunt.Counter;

public interface ICounterStore
{
    int Read();

    void Write(int value);

    bool CompareAndSet(int expected, int next);
}

public sealed class Counter
{
    private readonly ICounterStore _store;

    public Counter(ICounterStore store)
    {
        _store = store;
    }

    public void Increment()
    {
        while (true)
        {
            int current = _store.Read();
            if (_store.CompareAndSet(current, current + 1))
            {
                return;
            }
        }
    }
}
