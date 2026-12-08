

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
        public Result<List<PaymentResult>> GetPaymentsAsync(CancellationToken cancellationToken)
        {
            var paymentResults = new List<PaymentResult>
            {
                new PaymentResult("txn_123", 100.00m, "USD", true),
                new PaymentResult("txn_456", 50.00m, "EUR", false)
            };  
            return Result<List<PaymentResult>>.Success(paymentResults);
        }





    }
}
