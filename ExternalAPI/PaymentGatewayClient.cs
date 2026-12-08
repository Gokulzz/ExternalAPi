using ExternalAPI;
using System.Net;

public sealed class PaymentGatewayClient(HttpClient httpClient)
    : IPaymentGateway
{
    public async Task<Result<PaymentResult>> CreatePaymentAsync(
        CreatePaymentRequest request,
        string idempotencyKey,
        CancellationToken ct)
    {
        try
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "api/payments")
            {
                Content = JsonContent.Create(request)
            };
            httpRequest.Headers.Add("Idempotency-Key", idempotencyKey);
            using var response = await httpClient.SendAsync(httpRequest, ct);
            if (!response.IsSuccessStatusCode)
            {
                var error = response.StatusCode switch
                {
                    HttpStatusCode.BadRequest => new Error("INVALID_REQUEST", "Invalid payment request"),
                    HttpStatusCode.Conflict => new Error("DUPLICATE_PAYMENT", "Duplicate payment request"),
                    _ => new Error("PAYMENT_PROVIDER_ERROR", "Payment provider error")
                };
                return Result<PaymentResult>.Failure(error);
            }

            var providerResponse = await response.Content
                .ReadFromJsonAsync<PaymentProviderResponse>(
                    cancellationToken: ct);

            if (providerResponse is null)
                return Result<PaymentResult>.Failure(new Error("INVALID_RESPONSE", "Invalid payment provider response"));

            return Result<PaymentResult>.Success(new PaymentResult(
                providerResponse.TransactionId,
                providerResponse.Amount,
                providerResponse.Currency,
                providerResponse.Status == "Success"
            ));
        }
        catch(HttpRequestException)
        {
            return Result<PaymentResult>.Failure(new Error("Payment_Provider_Unavailable", "Payment provider is currently unavailable"));
        }
       
    }
 
}