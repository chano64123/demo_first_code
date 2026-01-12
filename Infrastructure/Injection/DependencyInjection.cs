using Infrastructure.Persistence.SqlServer.Context;
using Infrastructure.Persistence.SqlServer.Credentials;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.Injection;
public static class DependencyInjection {
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
        services.AddCredentials(configuration);
        services.AddContext();
    }

    private static void AddCredentials(this IServiceCollection services, IConfiguration configuration) {
        services.AddOptions<SqlServerCredentials>().Bind(configuration.GetSection(SqlServerCredentials.SectionName)).ValidateDataAnnotations().ValidateOnStart();
    }

    private static void AddContext(this IServiceCollection services) {
        IOptions<SqlServerCredentials> jsqlServerCredentials = services.BuildServiceProvider().GetRequiredService<IOptions<SqlServerCredentials>>();
        services.AddDbContext<EntityFrameworkDbContext>(options => options.UseSqlServer(jsqlServerCredentials.Value.DemoFirstCode.ConnectionString));
        services.AddSingleton<DapperDbContext>();
    }
}
