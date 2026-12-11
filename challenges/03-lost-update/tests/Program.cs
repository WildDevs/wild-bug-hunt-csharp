namespace WildBugHunt.Counter;

public static class Program
{
    public static void Main()
    {
        TwoConcurrentIncrementsBothCount();
        SequentialIncrementsStillWork();
        TestSupport.Finish();
    }

    private static void TwoConcurrentIncrementsBothCount()
    {
        BarrierStore store = new();
        Counter counter = new(store);

        Thread first = new(counter.Increment);
        Thread second = new(counter.Increment);
        first.Start();
        second.Start();
        first.Join();
        second.Join();

        TestSupport.Equal(2, store.Read(), "both increments are kept");
    }

    private static void SequentialIncrementsStillWork()
    {
        MemoryStore store = new(1);
        Counter counter = new(store);
        counter.Increment();
        counter.Increment();
        TestSupport.Equal(3, store.Read(), "sequential increments still count");
    }

    private sealed class MemoryStore : ICounterStore
    {
        private int _value;

        public MemoryStore(int value)
        {
            _value = value;
        }

        public int Read() => _value;

        public void Write(int value) => _value = value;

        public bool CompareAndSet(int expected, int next)
        {
            lock (this)
            {
                if (_value != expected)
                {
                    return false;
                }
                _value = next;
                return true;
            }
        }
    }

    /// <summary>
    /// Makes the first two reads happen before either write. Later reads do not
    /// wait, so a retry after a failed compare-and-set can finish.
    /// </summary>
    private sealed class BarrierStore : ICounterStore
    {
        private readonly Barrier _barrier = new(2);
        private int _reads;
        private int _value;

        public int Read()
        {
            int current = _value;
            if (Interlocked.Increment(ref _reads) <= 2)
            {
                _barrier.SignalAndWait();
            }
            return current;
        }

        public void Write(int value) => _value = value;

        public bool CompareAndSet(int expected, int next)
        {
            lock (this)
            {
                if (_value != expected)
                {
                    return false;
                }
                _value = next;
                return true;
            }
        }
    }
}
