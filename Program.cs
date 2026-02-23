
using apiUsuarios.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace apiUsuarios
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();


			//Configura do DbContext - SQLServer
			//EntityFramework SQLServer
			//Dependencia Microsoft.EntityFrameworkCore.SqlServer
			builder.Services.AddDbContext<AppDbContext>(options => 
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
				//Adicionar Scalar Api Reference (Parte Visual para testes da API)
				//Dependencia Scalar.AspNetCore
				app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
