using Amazon.S3.Transfer;
using Amazon.S3;
using Microsoft.Extensions.Options;
using Ujamaa.MediaStorage.Interfaces;
using Ujamaa.MediaStorage.Models.Envs;
using Ujamaa.MediaStorage.Models;

namespace Ujamaa.MediaStorage.Services
{
    /// <inheritdoc/>
    public class StorageService : IStorageService
    {
        private readonly StorageEnv _storageEnv;
        private readonly TransferUtility _fileTransfer;
        private readonly string _baseUrl;

        /// <summary>
        /// Inicializa uma nova instância do StorageService.
        /// </summary>
        /// <param name="storageEnv">Configurações do ambiente de armazenamento.</param>
        public StorageService(IOptions<StorageEnv> storageEnv)
        {
            _storageEnv = storageEnv.Value;
            AmazonS3Config config = new AmazonS3Config
            {
                ServiceURL = _storageEnv.Url,
                ForcePathStyle = true
            };

            IAmazonS3 s3Client = new AmazonS3Client(_storageEnv.Id, _storageEnv.Key, config);

            _fileTransfer = new TransferUtility(s3Client);
            _baseUrl = $"{_storageEnv.Url}/{_storageEnv.Bucket}";
        }

        /// <inheritdoc/>
        public async Task<string> UploadFileAsync(StorageUploadModel data)
        {
            TransferUtilityUploadRequest uploadRequest = new TransferUtilityUploadRequest();
            uploadRequest.InputStream = data.Stream;
            uploadRequest.BucketName = _storageEnv.Bucket;
            uploadRequest.ContentType = data.ContentType;
            uploadRequest.Key = $"{data.Path}/{data.Name}";

            if (data.IsPublic)
            {
                uploadRequest.CannedACL = S3CannedACL.PublicRead;
            }

            await _fileTransfer.UploadAsync(uploadRequest);

            return $"{_baseUrl}/{uploadRequest.Key}";
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteFileByUrlAsync(string url)
        {
            string key = url.Replace(_baseUrl, "");

            try
            {
                await _fileTransfer.S3Client.DeleteObjectAsync(_storageEnv.Bucket, key);
            }
            catch (Exception)
            {
                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }
    }
}