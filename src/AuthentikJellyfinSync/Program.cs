using AuthentikJellyfinSync.Config;

var builder = WebApplication.CreateBuilder(args);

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


var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new {status = "ok"}));


app.Run();