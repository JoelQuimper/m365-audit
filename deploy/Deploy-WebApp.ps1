# deploy app
param(    
    [Parameter(Mandatory = $true)]
    [string]$ResourceGroup,
    
    [Parameter(Mandatory = $true)]
    [string]$WebAppName,

    [Parameter(Mandatory = $true)]
    [string]$SolutionPath
)

"Starting deployment to Azure Web App: $WebAppName in Resource Group: $ResourceGroup"
$package = "$SolutionPath\M365AuditListener.zip"
"Building and publishing the web application..."
dotnet build $SolutionPath\M365AuditListener\M365AuditListener.csproj
dotnet publish $SolutionPath\M365AuditListener\M365AuditListener.csproj -c Release

$releasePath = "$SolutionPath\M365AuditListener\bin\Release\net8.0\publish"

# Remove appsettings.Development.json if it exists in the publish folder
"Verifying presence of appsettings.Development.json for removal..."
$devSettingsPath = "$releasePath\appsettings.Development.json"
if (Test-Path $devSettingsPath) {
    Remove-Item $devSettingsPath -Force
    "Removed appsettings.Development.json from publish output"
}

"Creating deployment package at $package ..."
Compress-Archive -Path $releasePath\* -DestinationPath $package

"Logging into Azure..."
az login
az webapp deploy --resource-group $ResourceGroup --name $WebAppName --src-path $package
"Deployment completed."

if (Test-Path $package) {
    Remove-Item $package -Force
    "Removed temporary package file"
}