using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;

namespace EventEase.Services
{
    public class FileShareService
    {
        private readonly ShareClient _shareClient;

        public FileShareService(IConfiguration configuration)
        {
            string connectionString = configuration["AzureStorage:ConnectionString"];

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Azure Storage connection string is not configured.");
            }

            _shareClient = new ShareClient(connectionString, "eventfiles");
            _shareClient.CreateIfNotExists();
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    throw new ArgumentException("File is empty or null.");
                }

                var directoryClient = _shareClient.GetRootDirectoryClient();
                string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
                var fileClient = directoryClient.GetFileClient(uniqueFileName);

                using (var stream = file.OpenReadStream())
                {
                    await fileClient.CreateAsync(stream.Length);
                    await fileClient.UploadRangeAsync(
                        new Azure.HttpRange(0, stream.Length),
                        stream);
                }

                return uniqueFileName;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading file to file share: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<ShareFileProperties>> ListFilesAsync()
        {
            try
            {
                var files = new List<ShareFileProperties>();
                var directoryClient = _shareClient.GetRootDirectoryClient();

                await foreach (ShareFileItem item in directoryClient.GetFilesAndDirectoriesAsync())
                {
                    if (!item.IsDirectory)
                    {
                        var fileClient = directoryClient.GetFileClient(item.Name);
                        var properties = await fileClient.GetPropertiesAsync();
                        files.Add(properties.Value);
                    }
                }
                return files;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error listing files: {ex.Message}", ex);
            }
        }
    }
}