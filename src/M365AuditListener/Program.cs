using M365AuditListener.Infrastructure.ApiKey;
using M365AuditListener.Infrastructure.Audit;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

// manage API keys - solution used from https://www.milanjovanovic.tech/blog/how-to-implement-api-key-authentication-in-aspnet-core
builder.Services.AddSingleton<IApiKeyValidator, ApiKeyValidator>(provider => 
    new ApiKeyValidator(builder.Configuration["WebhookAuthID"] ?? throw new InvalidOperationException("Missing WebhookAuthID configuration")));
builder.Services.AddSingleton<ApiKeyAuthorizationFilter>();

builder.Services.AddSingleton<ManagementApiClient>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    return new ManagementApiClient(
        config["AzureAd:TenantId"] ?? throw new InvalidOperationException("Missing AzureAd:TenantId configuration"),
        config["AzureAd:ClientId"] ?? throw new InvalidOperationException("Missing AzureAd:ClientId configuration"),
        config["AzureAd:ClientSecret"] ?? throw new InvalidOperationException("Missing AzureAd:ClientSecret configuration"),
        config["AzureAd:Scopes"]?.Split(',') ?? throw new InvalidOperationException("Missing AzureAd:Scopes configuration"));
});

var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
