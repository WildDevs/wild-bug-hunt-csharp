namespace WildBugHunt.Orders;

public static class Program
{
    public static void Main()
    {
        RetryDoesNotChargeTwice();
        SuccessfulPaymentIsReturned();
        ExhaustedRetryRethrowsTheError();
        TestSupport.Finish();
    }

    private static void RetryDoesNotChargeTwice()
    {
        RetryGateway gateway = new();
        PaymentService service = new();

        Receipt receipt = service.Submit(new Order("order-1", 4200, "key-1"), gateway, 2);

        TestSupport.Equal("receipt-1", receipt.Id, "the receipt is returned");
        TestSupport.Equal(1, gateway.Charges, "only one charge reaches the gateway");
    }

    private static void SuccessfulPaymentIsReturned()
    {
        Receipt receipt = new PaymentService().Submit(
            new Order("order-2", 100, "key-2"),
            new AlwaysSucceedsGateway(),
            2);
        TestSupport.Equal("receipt-2", receipt.Id, "a normal payment still works");
    }

    private static void ExhaustedRetryRethrowsTheError()
    {
        TestSupport.Throws<GatewayTimeout>(
            () => new PaymentService().Submit(new Order("order-3", 100, "key-3"), new AlwaysTimesOutGateway(), 2),
            "a repeated timeout is surfaced");
    }

    private sealed class RetryGateway : IGateway
    {
        private readonly Dictionary<string, Receipt> _seen = new();

        public int Charges { get; private set; }

        public Receipt Charge(IReadOnlyDictionary<string, object?> payload)
        {
            if (!payload.TryGetValue("idempotency_key", out object? keyValue) || keyValue is null)
            {
                Charges++;
                throw new GatewayTimeout("TIMEOUT");
            }

            string key = keyValue.ToString()!;
            if (!_seen.ContainsKey(key))
            {
                Charges++;
                _seen[key] = new Receipt($"receipt-{Charges}");
                throw new GatewayTimeout("TIMEOUT");
            }

            return _seen[key];
        }
    }

    private sealed class AlwaysSucceedsGateway : IGateway
    {
        public Receipt Charge(IReadOnlyDictionary<string, object?> payload) => new("receipt-2");
    }

    private sealed class AlwaysTimesOutGateway : IGateway
    {
        public Receipt Charge(IReadOnlyDictionary<string, object?> payload) => throw new GatewayTimeout("TIMEOUT");
    }
}
