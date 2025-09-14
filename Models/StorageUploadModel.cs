namespace Ujamaa.MediaStorage.Models
{
    /// <summary>
    /// Modelo para upload de arquivos para armazenamento.
    /// </summary>
    public class StorageUploadModel
    {
        /// <summary>
        /// Fluxo de dados do arquivo a ser carregado.
        /// </summary>
        public Stream Stream { get; set; } = Stream.Null;

        /// <summary>
        /// Caminho onde o arquivo será armazenado.
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// Nome do arquivo a ser carregado.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Tipo de conteúdo do arquivo (por exemplo, "image/png", "application/pdf").
        /// </summary>
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// Indica se o arquivo deve ser público ou privado.
        /// </summary>
        public bool IsPublic { get; set; } = false;
    }
}