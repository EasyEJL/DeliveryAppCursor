using DeliveriesApp.Components;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
	.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
	.AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
	options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services.AddControllersWithViews().AddMicrosoftIdentityUI();

builder.Services.AddRazorComponents()
	.AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.Configure<DeliveriesApp.Options.DeliveriesApiOptions>(builder.Configuration.GetSection("DeliveriesApi"));

builder.Services.AddHttpClient("DeliveriesApi", (sp, client) =>
{
	var cfg = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<DeliveriesApp.Options.DeliveriesApiOptions>>().Value;
	client.BaseAddress = new Uri(cfg.BaseUrl.TrimEnd('/') + "/");
});

builder.Services.AddScoped<DeliveriesApp.Services.IDeliveriesService, DeliveriesApp.Services.DeliveriesService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapRazorComponents<App>()
	.AddInteractiveServerRenderMode();

app.Run();
