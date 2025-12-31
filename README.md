# M365 Audit Listener

A .NET 8 web api application that listens to Microsoft 365 (Office 365) audit events via webhooks and processes them using the Office Management API.  This first version focus on receiving and validating webhook notifications, and fetching audit content securely using Azure AD authentication. It currently simply write the received audit in a temp file.  The futur release will persist it in Fabric for further analysis.

## Disclaimer

This project is provided "as is" as an example, without warranty of any kind, either expressed or implied. Use at your own risk. The author is not responsible for any damage or data loss that may occur from using this software.

## Overview

The M365 Audit Listener is an ASP.NET Core web application designed to:

- **Receive audit notifications** from Microsoft 365 via webhook subscriptions
- **Validate webhook requests** from the Office Management API
- **Fetch audit content** using the Management API with secure Azure AD authentication
- **Secure endpoints** with API key authentication, I recommend adding further security measures when deploying to production (e.g., IP whitelisting, content validation, etc.)

This application acts as a webhook receiver for the [Office Management API Activity Feed](https://learn.microsoft.com/en-us/office/office-365-management-api/office-365-management-activity-api-reference), enabling real-time monitoring of M365 activities.

## Features

- **Webhook Integration**: Receives M365 audit events through configured webhooks
- **Validation Support**: Handles the validation handshake required by the Office Management API
- **Secure Authentication**:
  - API Key validation for incoming webhook requests
  - Entra ID Client Credentials flow for M365 API access
- **Token Caching**: Implements token caching with automatic refresh

## Prerequisites

- **.NET 8 SDK** or later
- **Azure Subscription** with permissions to:
  - Create Entra application registrations
  - Assign and grant API permissions
  - Deploy web apps (for production)
- **Microsoft 365 Tenant** with audit log access enabled
- **VS Code** or **Visual Studio** (recommended)
- **Az CLI** installed for deployment scripts

## Configuration

### Environment Variables / appsettings.json

Update `appsettings.json` with the following settings:

```json
{
  "AzureAd": {
    "TenantId": "<your_azure_ad_tenant_id>",
    "ClientId": "<your_app_registration_client_id>",
    "ClientSecret": "<your_app_registration_client_secret>",
    "Scopes": "https://manage.office.com/.default"
  },
  "WebhookAuthID": "<webhook_authentication_key_from_m365>",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Required Configuration Steps

1. **Create Entra ID App Registration**:
   - Register an application in Entra ID
   - Create a client secret
   - Grant Microsoft Office Management API permissions (`ActivityFeed.Read`)

2. **Configure M365 Webhook Subscription**:
   - Use the "Create a subscription" section in `M365Audit-Subscription.ps1` script to create webhook subscriptions
   - The webhook URL must be publicly accessible and use HTTPS
   - The variable `$authId` is the value that will be passed by M365 Audit on each call to the webhook as a header `webhook-authid`.  This must match the `WebhookAuthID` in your configuration.
   - The `$authId` value used to set the subscription, is sent as a `webhook-authid` header with each webhook call and must match the `WebhookAuthID` setting in your configuration.

3. **For Development**:
   - Use `Start-DevTunnel.ps1` to expose local machine via dev tunnel
   - Or use ngrok/similar for local webhook testing

## Getting Started

### Build

```powershell
cd src
dotnet build
```

### Run Locally

```powershell
cd src
dotnet run --project M365AuditListener
```

The application will start on `https://localhost:7284` (HTTPS required).

### Verify It's Running

```powershell
curl -X GET https://localhost:7284/M365Audit \
  -H "webhook-authid: <your_webhook_auth_id>" 
```

## Deployment

### Azure Web App Deployment

```powershell
# Run the deployment script
./Deploy-WebApp.ps1 -ResourceGroup "your-rg" -WebAppName "your-app-name" -SolutionPath "your-solution-path"
```

## References

- [Microsoft Office Management API Documentation](https://learn.microsoft.com/en-us/office/office-365-management-api/office-365-management-api-overview)
- [Office Management Activity API](https://learn.microsoft.com/en-us/office/office-365-management-api/office-365-management-activity-api-reference)
- [Azure Identity and Access Management](https://learn.microsoft.com/en-us/entra/identity/)