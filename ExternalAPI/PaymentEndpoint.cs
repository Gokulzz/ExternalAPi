using Microsoft.AspNetCore.Mvc;

namespace ExternalAPI
{
    public static  class PaymentEndpoint
    {
        public static IEndpointRouteBuilder MapPaymentEndpoint(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapPost("/api/payments", async (CreatePaymentRequest request, PaymentService paymentService,
                [FromHeader(Name = "Idempotency-Key")] string idempotencyKey  ,
                CancellationToken cancellationToken) =>
            {

                if(string.IsNullOrWhiteSpace(idempotencyKey))
                {
                    return Results.BadRequest(new { Error = "Idempotency-Key header is required" });
                }
                var paymentResult = await paymentService.CreatePaymentAsync(request, idempotencyKey, cancellationToken);
                if(paymentResult.IsFailure)
                {
                    return Results.Problem(paymentResult.Error.Message, paymentResult.Error.Code);
                }
                return Results.Ok(paymentResult.Value); 
            })
            .WithName("CreatePayment");

            endpoints.MapGet("/api/payments", (PaymentService paymentService, CancellationToken cancellationToken) =>
            {
                var paymentResult = paymentService.GetPaymentsAsync(cancellationToken);
                if (paymentResult.IsFailure)
                {
                    return Results.Problem(paymentResult.Error.Message, paymentResult.Error.Code);
                }
                return Results.Ok(paymentResult.Value);
            })
            .WithName("GetPayment");

            return endpoints;
        }
    }
}
