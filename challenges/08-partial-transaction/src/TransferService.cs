namespace WildBugHunt.Transfers;

public sealed class AccountStore
{
    private readonly Dictionary<string, int> _accounts = new();

    public AccountStore(IReadOnlyDictionary<string, int> initial)
    {
        foreach ((string id, int balance) in initial)
        {
            _accounts[id] = balance;
        }
    }

    public int Balance(string accountId)
    {
        if (!_accounts.TryGetValue(accountId, out int balance))
        {
            throw new ArgumentException($"unknown account: {accountId}");
        }
        return balance;
    }

    public void SetBalance(string accountId, int balance) => _accounts[accountId] = balance;
}

public sealed record Transfer(string Source, string Target, int Amount);

public sealed class TransferService
{
    public Transfer Transfer(AccountStore store, string sourceId, string targetId, int amount)
    {
        int source = store.Balance(sourceId);
        int target = store.Balance(targetId);

        try
        {
            store.SetBalance(sourceId, source - amount);

            if (amount > 1000)
            {
                throw new ArgumentException("transfer limit exceeded");
            }

            store.SetBalance(targetId, target + amount);
            return new Transfer(sourceId, targetId, amount);
        }
        catch
        {
            store.SetBalance(sourceId, source);
            store.SetBalance(targetId, target);
            throw;
        }
    }
}
