using E_Commeerce.Web.Extentions;
using E_Commerce.Domain.Interfaces;
using E_Commerce.Persistation.Data.DataSeed;
using E_Commerce.Persistation.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace E_Commeerce.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Add services to the container.
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(); 

            builder.Services.AddDbContext<StoreDbContext>(
                options =>
                {
                    options.UseSqlServer( builder.Configuration.GetConnectionString("DefaultConnection"));
                });
            builder.Services.AddScoped<IDataIntializer,DataIntializer>();
            #endregion

            var app = builder.Build();


            #region DataSeed - Apply Migration
            app.MigrateDatabase();
            app.SeedData();

            #endregion

            #region Configure the HTTP request pipeline.
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();


            app.MapControllers(); 
            #endregion

            app.Run();
        }
    }
}
