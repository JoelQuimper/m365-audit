namespace M365AuditListener.Infrastructure.ApiKey;
public interface IApiKeyValidator
{
    bool IsValid(string apiKey);
}