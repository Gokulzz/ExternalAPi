namespace ExternalAPI
{
    public interface IPaymentGateway
    {
        public  Task<Result<PaymentResult>> CreatePaymentAsync(CreatePaymentRequest request, string idempotencyKey,CancellationToken cancellationToken);     
   
    }
}
