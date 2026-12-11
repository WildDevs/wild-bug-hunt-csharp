namespace WildBugHunt.Cache;

public static class Program
{
    public static async Task Main()
    {
        await TwoConcurrentRequestsShareOneLoad();
        await ACompletedValueIsReused();
        TestSupport.Finish();
    }

    private static async Task TwoConcurrentRequestsShareOneLoad()
    {
        int calls = 0;
        TaskCompletionSource<object> gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
        ValueCache cache = new(key =>
        {
            Interlocked.Increment(ref calls);
            return gate.Task;
        });

        Task<object> first = cache.GetAsync("profile");
        Task<object> second = cache.GetAsync("profile");
        gate.SetResult("loaded");

        object[] results = await Task.WhenAll(first, second);

        TestSupport.Equal(results[0], results[1], "both callers receive the same value");
        TestSupport.Equal(1, calls, "the loader runs once");
        TestSupport.Equal(1, cache.Loads, "the cache counts one load");
    }

    private static async Task ACompletedValueIsReused()
    {
        int calls = 0;
        ValueCache cache = new(key =>
        {
            Interlocked.Increment(ref calls);
            return Task.FromResult<object>("value");
        });

        await cache.GetAsync("profile");
        await cache.GetAsync("profile");

        TestSupport.Equal(1, calls, "a warm cache does not call the loader again");
    }
}
