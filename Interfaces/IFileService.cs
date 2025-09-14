namespace Ujamaa.MediaStorage.Interfaces
{
    /// <summary>
    /// Interface para serviços de manipulação de arquivos
    /// </summary>
    public interface IFileService
    {
        /// <summary>
        /// Converte uma imagem para o formato WebP
        /// </summary>
        /// <param name="stream">Fluxo de dados da imagem</param>
        /// <param name="name">Nome do arquivo</param>
        /// <param name="quality">Qualidade da imagem (0 a 100)</param>
        /// <param name="width">Largura opcional para redimensionamento</param>
        /// <param name="height">Altura opcional para redimensionamento</param>
        /// <returns>Fluxo de dados da imagem convertida</returns>
        Task<Stream> ImageToWebp(Stream stream, string name, int quality = 60, int? width = null, int? height = null);

        /// <summary>
        /// Gera um nome de arquivo único com base na extensão fornecida
        /// </summary>
        /// <param name="extension">Extensão do arquivo (ex: jpg, png)</param>
        /// <returns>Nome do arquivo gerado</returns>
        string GenerateFileName(string extension);

        /// <summary>
        /// Obtém o caminho base onde os arquivos são armazenados
        /// </summary>
        /// <returns>Caminho base como string</returns>
        string GetBasePath();

        /// <summary>
        /// Exclui um caminho temporário especificado
        /// </summary>
        /// <param name="path">Caminho a ser excluído</param>
        void DeleteTempPath(string path);
    }
}