using Autofac.Core;
using FirebirdSql.Data.Services;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Configuration;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.DataFeed.Services;

namespace Nop.Plugin.Misc.DataFeed.Infrastructure;

public class DependencyRegistrar : IDependencyRegistrar
{
    public void Register(IServiceCollection services, ITypeFinder typeFinder, AppSettings appSettings)
    {
        services.AddScoped<IFeedService, FeedService>();
        services.AddScoped<IFeedSchemaService, FeedSchemaService>();
        services.AddScoped<IFeedGeneratorService, FeedGeneratorService>();
        services.AddScoped<IFtpService, FtpService>();
    }

    public int Order => 1;
}