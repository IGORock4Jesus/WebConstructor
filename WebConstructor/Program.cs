using BrowserAPI;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using MudBlazor.Services;
using StackExchange.Redis;
using WebConstructor.Components;
using WebConstructor.Data;
using WebConstructor.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder
    .Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("Database"))
    .Configure<UserServiceOptions>(builder.Configuration.GetSection("Services:UserService"))
    .Configure<StackExcangeOptions>(builder.Configuration.GetSection("StackExchange"));

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<AuthenticationStateProvider, LocalStorageAuthenticationStateProvider>();

builder.Services.AddOptions();
builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();
builder.Services.AddAuthorizationCore(x =>
{
    // TODO: add polycies here
    x.AddPolicy("BeAsChika", x => x.RequireRole(Roles.User));
});

builder.Services.AddMudServices();

StackExcangeOptions redisOptions =
    builder.Configuration.GetSection("StackExchange").Get<StackExcangeOptions>()
    ?? throw new InvalidProgramException("Invalid stack exchange connection string");
builder
    .Services.AddSignalR()
    .AddStackExchangeRedis(x =>
    {
        x.Configuration.EndPoints.Add(redisOptions.Host, redisOptions.Port);
        x.Configuration.User = redisOptions.Username;
        x.Configuration.Password = redisOptions.Password;
        x.Configuration.ChannelPrefix = new RedisChannel(
            redisOptions.Prefix,
            RedisChannel.PatternMode.Literal
        );
    });

builder.Services.AddBrowserAPI();

builder
    .Services.AddScoped<UserService>()
    .AddScoped<AuthService>()
    .AddScoped<ApplicationService>()
    .AddScoped<Navigator>()
    .AddSingleton<NotificationService>();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) { }
else
{
    _ = app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.MapStaticAssets();
app.UseRouting();

app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
