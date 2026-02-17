using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Extension
{
    public static class PostgreSqlServiseExtension
    {
        public static void AddPostgreSqlDbCpntext(
            this IServiceCollection services, IConfiguration configuration
        )
        {
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("PostgreSQLConnection")));
        }
    }
}