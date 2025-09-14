using Microsoft.Extensions.DependencyInjection;
using Ujamaa.MediaStorage.Interfaces;
using Ujamaa.MediaStorage.Services;

namespace Ujamaa.MediaStorage
{
    /// <summary>
    /// Extensões para a coleção de serviços
    /// </summary>
    public static class IServiceCollectionExtension
    {
        /// <summary>
        /// Configura os serviços do Ujamaa
        /// </summary>
        /// <param name="services">Coleção de serviços onde os serviços serão registrados</param>
        /// <returns>Retorna a coleção de serviços configurada</returns>
        public static IServiceCollection UjamaaMediaStorageInjection(this IServiceCollection services)
        {
            services.AddSingleton<IFileService, FileService>();
            services.AddSingleton<IStorageService, StorageService>();

            return services;
        }

    }
}