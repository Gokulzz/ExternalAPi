using ExternalAPI;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Http.Resilience;
using System.Runtime;
using System.Transactions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Logging.AddAzureWebAppDiagnostics();
builder.Services.AddHttpClient<IPaymentGateway, PaymentGatewayClient>(options =>
{
    options.BaseAddress = new Uri(builder.Configuration["PaymentsAPI:BaseUrl"] ?? throw new InvalidOperationException("PaymentsAPI:BaseUrl is not configured."));
}).AddStandardResilienceHandler();

builder.Services.AddScoped<PaymentService>();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
}
//test to check CI
app.UseHttpsRedirection();
app.UseExceptionHandler();
app.MapPaymentEndpoint();   
app.UseHealthChecks("/health"); 


app.Run();


