using Azure.Identity;
using KVTest;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAzureKeyVault( 
    new Uri("https://demo-kv-stefanc.vault.azure.net/"), 
    new DefaultAzureCredential() 
);

builder.Services.Configure<DemoOptions>(
        builder.Configuration.GetSection(
            nameof(DemoOptions)
        )
    );

var app = builder.Build();

app.MapGet("/gewoon", (IConfiguration configuration) =>
{
    var gewoneSetting = configuration["GewoneSetting"];
    return $"{nameof(gewoneSetting)}:{gewoneSetting}";
});

app.MapGet("/secret", (IConfiguration configuration) =>
{
    var secretSetting = configuration["SecretSetting"];
    return $"{nameof(secretSetting)}:{secretSetting}";
});

app.MapGet("/kv", (IConfiguration configuration) =>
{
    var azureKVSetting = configuration["TestKey"];
    return $"{nameof(azureKVSetting)}:{azureKVSetting}";
});

app.MapGet("/options", (IOptions<DemoOptions> o) =>
{
    var options = o.Value.KijkEensAan;
    return $"{nameof(options)}:{options}";
});

app.Run();
