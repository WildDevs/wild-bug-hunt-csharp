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
        int current = _store.Read();
        _store.Write(current + 1);
    }
}
