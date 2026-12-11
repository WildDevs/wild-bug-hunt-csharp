namespace WildBugHunt.Orders;

public sealed class GatewayTimeout : Exception
{
    public GatewayTimeout(string code) : base(code)
    {
        Code = code;
    }

    public string Code { get; }
}

public sealed record Order(string Id, int Amount, string IdempotencyKey);

public sealed record Receipt(string Id);

public interface IGateway
{
    Receipt Charge(IReadOnlyDictionary<string, object?> payload);
}

public sealed class PaymentService
{
    public Receipt Submit(Order order, IGateway gateway, int retries)
    {
        Exception? lastError = null;
        int attempts = Math.Max(1, retries);

        for (int attempt = 0; attempt < attempts; attempt++)
        {
            try
            {
                return gateway.Charge(new Dictionary<string, object?>
                {
                    ["amount"] = order.Amount,
                    ["idempotency_key"] = order.IdempotencyKey,
                });
            }
            catch (GatewayTimeout error)
            {
                lastError = error;
            }
        }

        if (lastError is not null)
        {
            throw lastError;
        }

        throw new InvalidOperationException("order failed without an error");
    }
}
