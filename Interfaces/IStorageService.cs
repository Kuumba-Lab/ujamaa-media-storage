using Ujamaa.MediaStorage.Models;

namespace Ujamaa.MediaStorage.Interfaces
{
    /// <summary>
    /// Interface para serviços de armazenamento
    /// </summary>
    public interface IStorageService
    {
        /// <summary>
        /// Faz o upload de um arquivo para o armazenamento
        /// </summary>
        /// <param name="data">Modelo de upload contendo os dados do arquivo</param>
        /// <returns>URL do arquivo armazenado</returns>
        Task<string> UploadFileAsync(StorageUploadModel data);

        /// <summary>
        /// Exclui um arquivo do armazenamento usando sua URL
        /// </summary>
        /// <param name="url">URL do arquivo a ser excluído</param>
        /// <returns>True se a exclusão foi bem-sucedida, caso contrário, false</returns>
        Task<bool> DeleteFileByUrlAsync(string url);
    }
}