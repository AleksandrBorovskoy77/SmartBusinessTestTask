
using SmartBusinessTestTask.Api.Middleware;
using SmartBusinessTestTask.Application.Interfaces;
using SmartBusinessTestTask.Application.Services;
using SmartBusinessTestTask.Domain.Entities;
using SmartBusinessTestTask.Domain.Interfaces;
using SmartBusinessTestTask.Domain.Services;
using SmartBusinessTestTask.Infrastructure;
using SmartBusinessTestTask.Infrastructure.Repositories;
using SmartBusinessTestTask.Infrastructure.Repositories.Interfaces;

namespace SmartBusinessTestTask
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

            builder.Services.AddDbContext<SmartBusinessTestTaskDbContext>();

            builder.Services.AddTransient<IContractAppService, ContractAppService>();

            builder.Services.AddTransient<IContractDomainService, ContractDomainService>();

            builder.Services.AddTransient<IContractRepository, ContractRepository>();
            builder.Services.AddTransient<IProductionFacilityRepository, ProductionFacilityRepository>();
            builder.Services.AddTransient<IProcessEquipmentTypeRepository, ProcessEquipmentTypeRepository>();

            builder.Services.AddSingleton<IContractChannel, ContractChannel>();
            builder.Services.AddHostedService<ContractBackgroundService>();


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

            app.UseMiddleware<ApiKeyMiddleware>();

            app.Run();
        }
    }
}
