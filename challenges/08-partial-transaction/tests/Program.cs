namespace WildBugHunt.Transfers;

public static class Program
{
    public static void Main()
    {
        ValidTransferUpdatesBothAccounts();
        RejectedTransferDoesNotKeepDebit();
        UnrelatedAccountIsUntouched();
        TestSupport.Finish();
    }

    private static void ValidTransferUpdatesBothAccounts()
    {
        AccountStore store = new(new Dictionary<string, int>
        {
            ["alice"] = 100,
            ["bob"] = 20,
        });

        new TransferService().Transfer(store, "alice", "bob", 30);

        TestSupport.Equal(70, store.Balance("alice"), "the source is debited");
        TestSupport.Equal(50, store.Balance("bob"), "the target is credited");
    }

    private static void RejectedTransferDoesNotKeepDebit()
    {
        AccountStore store = new(new Dictionary<string, int>
        {
            ["alice"] = 100,
            ["bob"] = 20,
        });

        TestSupport.Throws<ArgumentException>(
            () => new TransferService().Transfer(store, "alice", "bob", 1500),
            "the limit rejects the transfer");

        TestSupport.Equal(100, store.Balance("alice"), "the rejected debit is rolled back");
        TestSupport.Equal(20, store.Balance("bob"), "the target is unchanged");
    }

    private static void UnrelatedAccountIsUntouched()
    {
        AccountStore store = new(new Dictionary<string, int>
        {
            ["alice"] = 100,
            ["bob"] = 20,
            ["carol"] = 5,
        });

        TestSupport.Throws<ArgumentException>(
            () => new TransferService().Transfer(store, "alice", "bob", 5000),
            "the limit rejects the transfer");

        TestSupport.Equal(5, store.Balance("carol"), "an unrelated account is untouched");
    }
}
