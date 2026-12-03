namespace ExternalAPI
{
    public sealed record PaymentResult(
        string TransactionId,
        decimal Amount,
        string Currency,
        bool IsSuccessful
    );
}
