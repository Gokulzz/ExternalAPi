namespace ExternalAPI
{
    public sealed record PaymentProviderResponse(
      string TransactionId,
      string CustomerId,
      long Amount,
      string Currency,
      string Status,
      DateTime CreatedAt
  );
}
