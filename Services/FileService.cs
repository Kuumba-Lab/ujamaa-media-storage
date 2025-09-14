using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp;
using System.Globalization;
using Ujamaa.MediaStorage.Interfaces;

namespace Ujamaa.MediaStorage.Services
{
    /// <inheritdoc/>
    public class FileService : IFileService
    {
        private readonly string _basePath;

        /// <summary>
        /// Inicializa uma nova instância do FileService
        /// </summary>
        public FileService()
        {
            _basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ujamaa");
            
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        /// <inheritdoc/>
        public async Task<Stream> ImageToWebp(Stream stream, string name, int quality = 60, int? width = null, int? height = null)
        {
            using var image = await Image.LoadAsync(stream);

            if (width.HasValue && height.HasValue)
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Mode = ResizeMode.Crop,
                    Size = new Size(width.Value, height.Value),
                    Compand = true
                }));
            }

            var encoder = new WebpEncoder()
            {
                Quality = quality,
                Method = WebpEncodingMethod.BestQuality,
            };

            string filename = Path.Combine(_basePath, name);
            await image.SaveAsWebpAsync(filename, encoder);

            Stream responseStrem = new FileStream(filename, FileMode.Open);
            File.Delete(filename);

            return responseStrem;
        }

        /// <inheritdoc/>
        public string GenerateFileName(string extension)
        {
            string date = DateTime.UtcNow.ToString("dd-M-yyyy-HH-mm-ss", CultureInfo.InvariantCulture);
            return $"{Guid.NewGuid()}-{date}.{extension.Replace(".", string.Empty).ToLower()}";
        }

        /// <inheritdoc/>
        public string GetBasePath()
        {
            return _basePath;
        }

        /// <inheritdoc/>
        public void DeleteTempPath(string path)
        {
            if (Directory.Exists(path))
            {
                foreach (string file in Directory.EnumerateFiles(path))
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                    File.Delete(file);
                }

                foreach (string subdirectory in Directory.EnumerateDirectories(path))
                {
                    DeleteTempPath(subdirectory);
                }
                
                Directory.Delete(path);
            }
            else if (File.Exists(path))
            {
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
            }
        }
    }
}