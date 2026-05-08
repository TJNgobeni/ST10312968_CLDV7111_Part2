using Azure;
using Azure.Data.Tables;

namespace EventEase.Models
{
    public class BookingLog : ITableEntity
    {
        public string PartitionKey { get; set; } = "Bookings";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string CustomerName { get; set; }
        public string VenueName { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = "Created";
    }
}