using BackendMonorepo.Cqrs.EventSourcing.Infrastructure;
using BackendMonorepo.Translations.src.Infrastructure.Delivery;
using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using LanguagesApiRead = BackendMonorepo.Translations.src.Infrastructure.Projection.Language.Api.LanguagesController;
using LanguagesApiWrite = BackendMonorepo.Translations.src.Infrastructure.Domain.Language.Api.LanguageController;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<TranslationsReadDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("ReadDb"))
        .UseSnakeCaseNamingConvention()
        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

builder.Services.AddDbContext<TranslationsWriteDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("WriteDb"))
        .UseSnakeCaseNamingConvention());


builder.Services.AddControllers().AddApplicationPart(typeof(LanguagesApiWrite).Assembly).AddApplicationPart(typeof(LanguagesApiRead).Assembly);

builder.Services.AddSingleton(_ => new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMq:Host"] ?? "localhost",
    Port = 5672,
    UserName = builder.Configuration["RabbitMq:User"] ?? "guest",
    Password = builder.Configuration["RabbitMq:Pass"] ?? "guest",
});

builder.Services.AddSingleton<RabbitConnectionProvider>();

Bootstrap.Register(builder.Services);

WebApplication app = builder.Build();

app.MapControllers();

app.Run();
