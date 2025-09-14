namespace Ujamaa.MediaStorage.Models.Envs
{
    /// <summary>
    /// Representa as configurações do ambiente de armazenamento.
    /// </summary>
    public class StorageEnv
    {
        /// <summary>
        /// ID do objeto armazenado.
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Chave do objeto armazenado.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Bucket onde o objeto está armazenado.
        /// </summary>
        public string Bucket { get; set; } = string.Empty;

        /// <summary>
        /// URL para acessar o objeto armazenado.
        /// </summary>
        public string Url { get; set; } = string.Empty;
    }
}