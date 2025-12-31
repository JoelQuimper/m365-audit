using Microsoft.AspNetCore.Mvc;

namespace M365AuditListener.Infrastructure.ApiKey;
public class ApiKeyAttribute : ServiceFilterAttribute
{
    public ApiKeyAttribute()
        : base(typeof(ApiKeyAuthorizationFilter))
    {
    }
}