
using IntegrationTesting.WebApi.Data;
using IntegrationTesting.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using RayAuditLog;
using RayAuditLog.Core;
using RayAuditLog.EF;
using RayAuditLog.EF.Data;
using Serilog;
using System.Data.Entity.Infrastructure.Interception;

namespace IntegrationTesting.WebApi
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



            builder.Host.UseSerilog(); 
            builder.Services.AddScoped<AppDbContext>();
            builder.Services.AddScoped<AuditInterceptor>(); 
            builder.Services.AddSingleton<IRayAuditLog, RayAuditLogger>();

            //serilog 
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateLogger();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var interceptor = scope.ServiceProvider.GetRequiredService<AuditInterceptor>();
                DbInterception.Add(interceptor);
            }


            //create customer
            app.MapPost("/customers", async ([FromBody] Customer customer, AppDbContext context ) =>
            {
                context.Customers.Add(customer);
                await context.SaveChangesAsync(); 
            });


            //update customer
            app.MapPut("/customers/{id}", async (int id, [FromBody]UpdateCustomerDto dto, AppDbContext context) => {
                
                var customer = await context.Customers.FindAsync(id);
                if (customer is null)
                {
                    return Results.NotFound();
                }

                customer.Name = dto.Name;
                customer.Email = dto.Email;

                await context.SaveChangesAsync(); 

                return Results.Ok(customer);
            });

            //delete customer 
            app.MapDelete("/customers/{id}", async (int id, [FromBody] Customer customer, [FromServices] AppDbContext contex) =>
            {
                
            }); 


            app.Run();
        }
    }
}
