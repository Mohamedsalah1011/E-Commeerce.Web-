using E_Commerce.Domain.Interfaces;
using E_Commerce.Persistation.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace E_Commeerce.Web.Extentions
{
    public static class WepApplicationRegisteration
    {
        public static WebApplication MigrateDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var DbContextService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            if (DbContextService.Database.GetPendingMigrations().Any())
            {
                DbContextService.Database.Migrate();
            }
            return app;
        }

        public static WebApplication SeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dataIntializerService = scope.ServiceProvider.GetRequiredService<IDataIntializer>();
            dataIntializerService.Initialize();
            return app;
        }
    }
}
