

namespace ExternalAPI
{
    public class PaymentService
    {
        private readonly IPaymentGateway paymentGateway;
        public PaymentService(IPaymentGateway paymentGateway)
        {
            this.paymentGateway = paymentGateway;
        }

        public async Task<Result<PaymentResult>> CreatePaymentAsync(CreatePaymentRequest request, string idempotencyKey, CancellationToken cancellationToken)
        {
            return await paymentGateway.CreatePaymentAsync(request, idempotencyKey, cancellationToken);
        }   

 



    }
}
