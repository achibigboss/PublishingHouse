
using Microsoft.Data.SqlClient;
using PublishingHouse.Repositories.UOF;
using PublishingHouse.Services;
using PublishingHouse.Services.Interfaces.Repositories;
using PublishingHouse.Services.Interfaces.services;
using System.Data;

namespace PublishingHouse.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<IProductService, ProductService>();
            ////builder.Services.AddScoped<>
            //builder.Services.AddSingleton<IDbConnection>(sp =>
            //    new SqlConnection());

            //builder.Services.AddSingleton<IUnitOfWork, UnitOfWork>();
            var connectionString =
            "Server=DESKTOP-RA14EMS;" +
    "Database=PublishingHouse.Database;" +
    "Trusted_Connection=True;" +   // Windows Authentication
    "Encrypt=True;" +
    "TrustServerCertificate=False;";

            builder.Services.AddScoped<IDbConnection>(sp =>
                new SqlConnection(connectionString));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
