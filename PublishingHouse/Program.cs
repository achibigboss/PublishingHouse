using System.Data;
using Microsoft.Data.SqlClient;
using PublishingHouse.Repositories.UOF;
using PublishingHouse.Services;
using PublishingHouse.Services.Interfaces.services;
using PublishingHouse.Services.Interfaces.Repositories;

namespace PublishingHouse
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped<IDbConnection>(_ =>
                new SqlConnection(builder.Configuration.GetConnectionString("PublishingHouse")));

            builder.Services.AddScoped<IUnitOfWork>(sp =>
                UnitOfWorkFactory.Create(sp.GetRequiredService<IDbConnection>()));

            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IAuthorService, AuthorService>();

            var app = builder.Build();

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