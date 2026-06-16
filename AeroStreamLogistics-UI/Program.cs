using AeroStreamLogistics_UI.Components;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.AspNetCore.Authentication;
using AeroStreamLogistics_UI.Services;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// RAZOR COMPONENTS
// ------------------------------------------------------------
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ------------------------------------------------------------
// MICROSOFT ENTRA ID (AZURE AD) AUTHENTICATION
// ------------------------------------------------------------
// This reads AzureAd: { Instance, TenantId, ClientId, ClientSecret, CallbackPath }
builder.Services.AddMicrosoftIdentityWebAppAuthentication(builder.Configuration, "AzureAd")
    .EnableTokenAcquisitionToCallDownstreamApi(builder.Configuration.GetSection("AzureAd:Scopes").Get<string[]>())
    .AddInMemoryTokenCaches();


// Authorization
builder.Services.AddAuthorization();

// ------------------------------------------------------------
// API CLIENT + BEARER TOKEN HANDLER
// ------------------------------------------------------------
builder.Services.AddTransient<BearerTokenHandler>();

var apiBase = builder.Configuration["Api:BaseUrl"] ?? "https://localhost:7007/";

builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBase);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
})
.AddHttpMessageHandler<BearerTokenHandler>();

var app = builder.Build();

// ------------------------------------------------------------
// PIPELINE
// ------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// ------------------------------------------------------------
// ROOT LOGIN REDIRECT LOGIC
// ------------------------------------------------------------
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" || context.Request.Path == string.Empty)
    {
        if (context.User?.Identity?.IsAuthenticated == true)
        {
            context.Response.Redirect("/dashboard");
            return;
        }

        await context.ChallengeAsync(
            OpenIdConnectDefaults.AuthenticationScheme,
            new AuthenticationProperties { RedirectUri = "/dashboard" }
        );

        return;
    }

    await next();
});

// ------------------------------------------------------------
// LOGOUT ENDPOINT
// ------------------------------------------------------------
app.MapGet("/signout", async (HttpContext context) =>
{
    await context.SignOutAsync();
    await context.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
    context.Response.Redirect("/");
});

// ------------------------------------------------------------
// RAZOR COMPONENTS
// ------------------------------------------------------------
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
