using Azure.Storage.Queues;
using System.Text;

namespace EventEase.Services
{
    public class QueueStorageService
    {
        private readonly QueueClient _queueClient;

        public QueueStorageService(IConfiguration configuration)
        {
            string connectionString = configuration["AzureStorage:ConnectionString"];

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Azure Storage connection string is not configured.");
            }

            _queueClient = new QueueClient(connectionString, "bookingqueue");
            _queueClient.CreateIfNotExists();
        }

        public async Task SendMessageAsync(string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message))
                {
                    throw new ArgumentException("Message cannot be empty.");
                }

                string encodedMessage = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));
                await _queueClient.SendMessageAsync(encodedMessage);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending queue message: {ex.Message}", ex);
            }
        }

        public async Task<int> GetQueueLengthAsync()
        {
            try
            {
                var properties = await _queueClient.GetPropertiesAsync();
                return properties.Value.ApproximateMessagesCount;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting queue length: {ex.Message}", ex);
            }
        }
    }
}