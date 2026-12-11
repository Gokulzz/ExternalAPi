using Azure.Monitor.OpenTelemetry.AspNetCore;
using ExternalAPI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;


var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsProduction())
{
    builder.Services.AddOpenTelemetry()
        .UseAzureMonitor();
}
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Logging.AddAzureWebAppDiagnostics();
builder.Services.AddOptions<PaymentAPIOptions>()
    .Bind(builder.Configuration.GetSection(PaymentAPIOptions.Name))
    .Validate(options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _), "BaseUrl must be a valid absolute URL.")
    .ValidateOnStart();
builder.Services.AddHttpClient<IPaymentGateway, PaymentGatewayClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<PaymentAPIOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);

})
.AddStandardResilienceHandler();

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


