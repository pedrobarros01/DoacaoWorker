using Doacao.Application.UseCases.Donate.AddDonate;
using Doacao.Domain.DomainService;
using Doacao.Domain.Entities;
using Doacao.Domain.Interfaces;
using Doacao.Domain.Interfaces.Repositories;
using Doacao.Infra.Data;
using Doacao.Infra.Messaging.Consumer;
using Doacao.Infra.Persistence;
using Doacao.Infra.Repositories;
using Doacao.Infra.Settings;
using Doacao.Logger;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;
using System.Threading.Channels;

namespace Doacao.Worker.Extensions;

public static class ProgramExtensions
{

    public static IServiceCollection ConfigureWorker(this IServiceCollection services)
    {
        //services.AddHostedService<Worker>();
        services.AddHostedService<LoggerWorker>();

        return services;
    }
    public static IServiceCollection ConfigureDomain(this IServiceCollection services)
    {
        services.AddScoped<ICampaignDomainService, CampaignDomainService>();
        services.AddScoped<IDonateDomainService, DonateDomainService>();
        return services;
    }
    public static IServiceCollection ConfigureApplication(this IServiceCollection services)
    {
        

        services.AddScoped<IAddDonateUseCase, AddDonateUseCase>();
        return services;
    }
    public static IServiceCollection ConfigureInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqSettings = configuration.GetSection("RabbitMQ").Get<RabbitMqSettings>();
        if (rabbitMqSettings == null ||
        string.IsNullOrWhiteSpace(rabbitMqSettings.Host) ||
        string.IsNullOrWhiteSpace(rabbitMqSettings.Username) ||
        string.IsNullOrWhiteSpace(rabbitMqSettings.Password) ||
        string.IsNullOrWhiteSpace(rabbitMqSettings.KeyQueueDonateReceived))
        {
            throw new InvalidOperationException("RabbitMQ não configurado, verifique as ENVs do projeto");
        }
        var databaseConnection = configuration.GetSection("ConnectionStrings").Get<ConnectionStrings>();
        if (databaseConnection == null ||
        string.IsNullOrWhiteSpace(databaseConnection.DefaultConnection))
        {
            throw new InvalidOperationException("String de conexão com o bancode não configurada, verifique as ENVs do projeto");
        }
        services.AddDbContext<WorkerDbContext>(options =>
        {
            options.UseNpgsql(
                databaseConnection.DefaultConnection,
                npgsql =>
                {
                    npgsql.MigrationsHistoryTable(
                        "__EFMigrationsHistory_Worker",
                        "public"
                    );

                    npgsql.MigrationsAssembly(
                        "Doacao.Infra"
                    );
                });
        });

        services.AddDbContext<SharedDbContext>(options =>
        {
            options.UseNpgsql(
                databaseConnection.DefaultConnection,
                npgsql =>
                {
                    npgsql.MigrationsHistoryTable(
                        "__EFMigrationsHistory_Shared",
                        "public"
                    );

                    npgsql.MigrationsAssembly(
                        "Doacao.Infra"
                    );
                });
        });

        services.AddMassTransit(
            x =>
            {
                x.AddConsumer<DonateReceivedConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(
                       host: rabbitMqSettings.Host,
                       virtualHost: rabbitMqSettings.VirtualHost ?? "/",
                       h =>
                       {
                           h.Username(rabbitMqSettings.Username);
                           h.Password(rabbitMqSettings.Password);
                       }
                    );
                    cfg.ReceiveEndpoint(rabbitMqSettings.KeyQueueDonateReceived, e =>
                    {
                        e.ConfigureConsumer<DonateReceivedConsumer>(context);
                    });

                    
                    cfg.ConfigureEndpoints(context);

                });
            }

        );

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        services.AddSingleton(Channel.CreateUnbounded<Log>());
        services.AddSingleton<ILoggerProvider, DatabaseLoggerProvider>();
        return services;
    }
    public static IServiceCollection ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DoacaoSettings>(configuration);
        return services;
    }
    public static IHost ApplyMigrations(this IHost app, IConfiguration configuration)
    {
        using (var scope = app.Services.CreateScope())
        {
            var apply = configuration.GetValue<bool>("ApplyCampaignMigration");
            
            var workerDb = scope.ServiceProvider
                .GetRequiredService<WorkerDbContext>();

            var sharedDb = scope.ServiceProvider
                .GetRequiredService<SharedDbContext>();
            workerDb.Database.Migrate();
            if (apply)
            {
                sharedDb.Database.Migrate();
            }
        }
        return app;
    }
}
