using Microsoft.Extensions.Configuration;

namespace PublishingHouse.Tests.configuration;

internal static class ConfigurationManager
{
    private static readonly IConfiguration Configuration =
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
    
    public static string ConnectionString => Configuration.GetConnectionString("PublishingHouse") ?? throw new InvalidOperationException("Connection string 'PublishingHouse' was not found.");
}