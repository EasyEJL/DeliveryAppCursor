# DeliveriesApp

A Blazor Web App (server-side interactive) that shows deliveries grouped by Today, Tomorrow, and Future. Items include order number, customer name, total pounds, and a "Send Now" action. Authentication is via Azure Entra ID.

## Prerequisites
- .NET 8 SDK
- Azure Entra ID tenant access
- Backend Deliveries API (with endpoints: `/deliveries/today`, `/deliveries/tomorrow`, `/deliveries/future`, and `POST /deliveries/{orderNumber}/send`), protected by Azure Entra (JWT Bearer)

## Configure Azure Entra ID (App registrations)
1. Register a Web app:
   - Redirect URI: `https://localhost:5001/signin-oidc` (adjust port) or the deployed URL `/signin-oidc`
   - Expose API: none required for this app
   - Get: Tenant ID, Client ID
2. Register/Configure your Deliveries API (if not already):
   - Expose an Application ID URI: `api://<API_CLIENT_ID>`
   - Define scope or use `.default` application permission

## App configuration
Update `appsettings.json`:
```json
{
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "Domain": "<tenantName>.onmicrosoft.com",
    "TenantId": "<tenant-guid>",
    "ClientId": "<client-guid>",
    "CallbackPath": "/signin-oidc"
  },
  "DeliveriesApi": {
    "BaseUrl": "https://<your-api-host>",
    "Scope": "api://<api-app-id-uri>/.default"
  }
}
```

## Run
```bash
export ASPNETCORE_URLS=http://localhost:5001
dotnet run --project DeliveriesApp
```
Open `http://localhost:5001` in a browser. Sign in with Entra ID.

## Notes
- Deliveries page: `/deliveries`
- Auth UI: `LoginDisplay` in the top bar.
- API calls use `ITokenAcquisition` to obtain an access token for the configured scope.