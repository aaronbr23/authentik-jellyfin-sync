using AuthentikJellyfinSync.Clients;
using AuthentikJellyfinSync.Config;
using System.Net.Http.Headers;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

static void ConfigureResilience(HttpStandardResilienceOptions options)
{
        options.Retry.DisableFor(HttpMethod.Post);
}

builder.Services.AddOptions<JellyfinOptions>()
        .Bind(builder.Configuration.GetSection(JellyfinOptions.SectionsName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

builder.Services.AddOptions<AuthentikOptions>()
        .Bind(builder.Configuration.GetSection(AuthentikOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

builder.Services.AddOptions<SecurityOptions>()
        .Bind(builder.Configuration.GetSection(SecurityOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

builder.Services
        .AddHttpClient<IJellyfinClient, JellyfinClient>(ConfigureJellyfinClient)
        .AddStandardResilienceHandler(ConfigureResilience);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
        app.MapGet("/debug/jellyfin-users", GetJellyfinUsers);
        app.MapGet("debug/jellyfin-users/{id}", GetUserByIdAsync);
        app.MapPost("/debug/jellyfin-users", CreateUserAsync);
        app.MapPost("debug/jellyfin-users/{id}/password", SetPasswordAsync);
        app.MapPost("debug/jellyfin-users/{id}/{newName}", RenameUserAsync);
        app.MapGet("debug/jellyfin-users/policies/disable/{id}", DisableUserAsync);
        app.MapGet("debug/jellyfin-users/policies/enable/{id}", EnableUserAsync);
}

app.MapGet("/health", () => Results.Ok(new {status = "ok"}));


app.Run();

static void ConfigureJellyfinClient(IServiceProvider services, HttpClient http)
{
        JellyfinOptions options = services.GetRequiredService<IOptions<JellyfinOptions>>().Value;

        http.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("MediaBrowser", $"Token=\"{options.ApiKey}\"");
}

static async Task<IReadOnlyList<JellyfinUser>> GetJellyfinUsers(IJellyfinClient client, CancellationToken ct)
{
        return await client.GetUsersAsync();
}

static async Task<JellyfinUser> GetUserByIdAsync(IJellyfinClient client, string id, CancellationToken ct)
{
        return await client.GetUserByIdAsync(id);
}

static async Task<JellyfinUser> CreateUserAsync(IJellyfinClient client, string name, CancellationToken ct)
{
        return await client.CreateUserAsync(name);
}

static async Task SetPasswordAsync(IJellyfinClient client, string id, string password)
{
        await client.SetPasswordAsync(id, password);
}

static async Task RenameUserAsync(IJellyfinClient client, string id, string newName)
{
        await client.RenameUserAsync(id, newName);
}

static async Task DisableUserAsync(IJellyfinClient client, string id)
{
        await client.DisableUserAsync(id);
}

static async Task EnableUserAsync(IJellyfinClient client, string id)
{
        await client.EnableUserAsync(id);
}