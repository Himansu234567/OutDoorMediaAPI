using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

using OutDoorMedia.Repository.Factory;
using OutDoorMedia.Repository.Repositories.Interfaces;
using OutDoorMedia.Repository.Repositories.Repository;

namespace OutDoorMedia.Repository.Container
{
    public static class CustomContainer
    {
        public static void AddCustomContainer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // 🔌 CONNECTION FACTORY (EXACT SAME STYLE AS ECLIP)
            IOutDoorMediaDBConnectionFactory factory =
                new OutDoorMediaDBConnectionFactory(
                    configuration.GetConnectionString("DBconnectionOutDoorMedia"));

            services.AddSingleton<IOutDoorMediaDBConnectionFactory>(factory);

            // 📦 REPOSITORIES
            services.AddScoped<IOutDoorMediaRepository, OutDoorMediaRepository>();
            services.AddScoped<IMasterDataRepository, MasterDataRepository>();
            services.AddScoped<ILoginRepository, LoginRepository>();
            services.AddScoped<IODTransaction, ODTransactionRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<INewsPaperRepository, NewsPaperRepository>();

            // Add more repositories here exactly like EclipApi
        }
    }
}
