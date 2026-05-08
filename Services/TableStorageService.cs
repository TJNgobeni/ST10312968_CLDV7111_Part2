using Azure.Data.Tables;
using EventEase.Models;

namespace EventEase.Services
{
    public class TableStorageService
    {
        private readonly TableClient _tableClient;

        public TableStorageService(IConfiguration configuration)
        {
            string connectionString = configuration["AzureStorage:ConnectionString"];

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Azure Storage connection string is not configured.");
            }

            _tableClient = new TableClient(new Uri($"https://{GetStorageAccountName(connectionString)}.table.core.windows.net"), "BookingLogs",
                new Azure.Data.Tables.TableSharedKeyCredential(
                    GetStorageAccountName(connectionString),
                    GetStorageAccountKey(connectionString)));

            // Alternative simpler approach:
            _tableClient = new TableClient(connectionString, "BookingLogs");
            _tableClient.CreateIfNotExists();
        }

        public async Task AddBookingLogAsync(BookingLog booking)
        {
            try
            {
                await _tableClient.AddEntityAsync(booking);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding booking log: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<BookingLog>> GetAllBookingLogsAsync()
        {
            try
            {
                var bookings = new List<BookingLog>();
                await foreach (var entity in _tableClient.QueryAsync<BookingLog>())
                {
                    bookings.Add(entity);
                }
                return bookings;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving booking logs: {ex.Message}", ex);
            }
        }

        private string GetStorageAccountName(string connectionString)
        {
            var parts = connectionString.Split(';');
            var namePart = parts.FirstOrDefault(p => p.StartsWith("BlobEndpoint="));
            if (namePart != null)
            {
                return namePart.Split('.')[1];
            }
            return string.Empty;
        }

        private string GetStorageAccountKey(string connectionString)
        {
            var parts = connectionString.Split(';');
            var keyPart = parts.FirstOrDefault(p => p.StartsWith("SharedAccessKey="));
            return keyPart?.Replace("SharedAccessKey=", "") ?? string.Empty;
        }
    }
}