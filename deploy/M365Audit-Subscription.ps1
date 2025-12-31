# PowerShell script to create an M365 Audit subscription
# For more detail, see https://learn.microsoft.com/en-us/office/office-365-management-api/office-365-management-activity-api-reference

### get access token using a rest call (client_credential flow)
$tenantId = "<your_tenant_id>"
$clientId = "<your_client_id>"
$clientSecret = "<your_client_secret>"
$scope = "https://manage.office.com/.default"

$tokenRequestParams = @{
    Method = 'POST'
    Uri    = "https://login.microsoftonline.com/$tenantId/oauth2/v2.0/token"
    Body = @{
        client_id = $clientId
        scope = $scope
        client_secret = $clientSecret
        grant_type = "client_credentials"
    } 
}
$authResult = Invoke-RestMethod @tokenRequestParams
$accessToken = $authResult.access_token

### Define base URI, webhook URL and AuthId
$baseUri = "https://manage.office.com/api/v1.0/$tenantId/activity/feed/subscriptions"
$webHookUrl = "<your_webhook_url>"
$authId = "<your_authid>"

### Create subscription for SharePoint Audit logs
$subscriptionRequestParams = @{
    Method = 'POST'
    Uri    = "$baseUri/start?contentType=Audit.SharePoint&PublisherIdentifier=$tenantId"
    Headers = @{
        Authorization = "Bearer $accessToken"
        "Content-Type"  = "application/json"
    }
    Body = @{
        webhook = @{
            address = $webHookUrl
            authId = $authId
        }
    } | ConvertTo-Json
}
$response = Invoke-RestMethod @subscriptionRequestParams
$response

### List existing subscriptions
$listSubscriptionsParams = @{
    Method = 'GET'
    Uri    = "$baseUri/list?PublisherIdentifier=$tenantId"
    Headers = @{
        Authorization = "Bearer $accessToken"
        "Content-Type"  = "application/json"
    }
}
$response = Invoke-RestMethod @listSubscriptionsParams
$response

### Remove a subscription
$removeSubscriptionParams = @{
    Method = 'POST'
    Uri    = "$baseUri/stop?contentType=Audit.SharePoint&PublisherIdentifier=$tenantId"
    Headers = @{
        Authorization = "Bearer $accessToken"
        "Content-Type"  = "application/json"
    }
}
$response = Invoke-RestMethod @removeSubscriptionParams
$response