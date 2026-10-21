using BackendMonorepo.Translations.src.Domain.Language.Command.CreateLanguage;
using BackendMonorepo.Translations.src.Domain.Language.Command.EditLanguage;
using BackendMonorepo.Translations.src.Domain.Language.Command.RemoveLanguage;
using BackendMonorepo.Translations.src.Domain.Language.Model;
using BackendMonorepo.Translations.src.Domain.Language.Model.Events;
using BackendMonorepo.Translations.src.Infrastructure.Domain.Language.Model;
using BackendMonorepo.Translations.src.Infrastructure.Logger;
using BackendMonorepo.Translations.src.Infrastructure.Persistence;
using BackendMonorepo.Translations.src.Infrastructure.ProcessManagers;
using BackendMonorepo.Translations.src.Infrastructure.Projection.Language.Consumer;
using BackendMonorepo.Translations.src.Infrastructure.Projection.Language.Model;
using BackendMonorepo.Translations.src.Projection.Language.Model;
using BackendMonorepo.Translations.src.Projection.Language.Query;
using BaseBootstrap = BackendMonorepo.Cqrs.Core.Infrastructure.Delivery.Bootstrap;

namespace BackendMonorepo.Translations.src.Infrastructure.Delivery;

public static class Bootstrap
{
    public static readonly Action<IServiceCollection> Register = static services => new BaseBootstrap(new Cqrs.Core.Infrastructure.Delivery.BootstrapArgs(Services: services, Logger: new ConsoleLogger(), EventDbContext: static sp => sp.GetRequiredService<TranslationsWriteDbContext>()))
            .Query<ListLanguagesQuery, List<LanguageProjection>, ListLanguagesHandler>(static deps =>
                deps.AddScoped<ILanguageView, EntityFrameworkLanguageView>())
            .Command<CreateLanguageCommand, CreateLanguageCommandHandler>(static deps => deps.AddScoped<ILanguageRepository, EntityFrameworkLanguages>())
            .Command<EditLanguageCommand, EditLanguageCommandHandler>(static deps => deps.AddScoped<ILanguageRepository, EntityFrameworkLanguages>())
            .Command<RemoveLanguageCommand, RemoveLanguageLanguageCommandHandler>(static deps => deps.AddScoped<ILanguageRepository, EntityFrameworkLanguages>())
            .ProcessManager<LanguageCreated, ConsoleWhenLanguageCreated>()
            .Consumer<LanguageConsumer>()
            .WithOutboxRelay()
            .Build();

}

