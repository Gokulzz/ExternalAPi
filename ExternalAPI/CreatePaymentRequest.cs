namespace ExternalAPI
{
    public sealed record CreatePaymentRequest(
      string CustomerId,
     long Amount,
     string Currency,
     string PaymentMethodId,
     string? Description
        );
  
}
