using Newtonsoft.Json.Linq;
using System.Net.Http.Json;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ExternalAPI.Tests
{
    public class UnitTest1
    {

       
        [Fact]
        public async Task CreatePayment_WhenProviderReturns201_ReturnsSuccesss()
        {
            //Arrange
            var handler = new FakeHttpHandler(request =>
            {
                Assert.Equal(HttpMethod.Post, request.Method);
                Assert.Equal("/api/payments", request.RequestUri!.AbsolutePath);
                Assert.Equal("key123", request.Headers.GetValues("Idempotency-Key").Single());
                return new HttpResponseMessage(HttpStatusCode.Created)
                {
                    Content = JsonContent.Create(new
                    {
                        transactionId = "txn_123",
                        amount = 1000,
                        currency = "USD",
                        status = "Success"
                    })
                };
            });
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://fake-provider-test/")
            };
            var paymentGateway = new PaymentGatewayClient(httpClient);
            var paymentRequest = new CreatePaymentRequest(
                                                "customer123",
                                                1000,
                                                "USD",
                                                "pm_abc123",
                                                "Order payment");
            var result = await paymentGateway.CreatePaymentAsync(paymentRequest, "key123", CancellationToken.None);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("txn_1234", result.Value.TransactionId);


        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, "INVALID_REQUEST" )]
        [InlineData(HttpStatusCode.Conflict, "DUPLICATE_PAYMENT")]
        public async Task CreatePayment_WhenProvideReturnsHTTPStatusCodeErrors_ReturnsFailure(HttpStatusCode statusCode, string errorCode)
        {
            //Arrange
            var handler = new FakeHttpHandler(request =>
            {
                Assert.Equal(HttpMethod.Post, request.Method);
                Assert.Equal("/api/payments", request.RequestUri!.AbsolutePath);
                Assert.Equal("key123", request.Headers.GetValues("Idempotency-Key").Single());
                return new HttpResponseMessage(statusCode);
            });
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://fake-provider-test/")
            };
            var paymentGateway = new PaymentGatewayClient(httpClient);
            var paymentRequest = new CreatePaymentRequest(
                                                "customer123",
                                                1000,
                                                "USD",
                                                "pm_abc123",
                                                "Order payment");
            var result = await paymentGateway.CreatePaymentAsync(paymentRequest, "key123", CancellationToken.None);

            //Assert
            Assert.True(result.IsFailure);
            Assert.Equal(errorCode, result.Error.Code);

        }

        [Fact]
        public async Task CreatePayment_WhenThrowHttpRequstException_ReturnsFailure()
        {
            var handler = new FakeHttpHandler(_ => throw new HttpRequestException());
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://fake-provider-test/")
            };
            var paymentGateway = new PaymentGatewayClient(httpClient);
            var paymentRequest = new CreatePaymentRequest(
                                                "customer123",
                                                1000,
                                                "USD",
                                                "pm_abc123",
                                                "Order payment");
            var result = await paymentGateway.CreatePaymentAsync(paymentRequest, "key123", CancellationToken.None);
            Assert.True(result.IsFailure);
            Assert.Equal("Payment_Provider_Unavailable", result.Error.Code);
        }

        [Fact]
        public async Task GetPayment_ReturnsListOfPayments()
        {
            //Arrange
            var paymentGatewaryMock = new Mock<IPaymentGateway>();
            var paymentService = new PaymentService(paymentGatewaryMock.Object);
            //Act   
            var result = paymentService.GetPaymentsAsync(CancellationToken.None);   
            //Assert
            Assert.True(result.IsSuccess);  
            Assert.Equal(2, result.Value.Count);    

        }

    }
}
