using AlertManagementAPI.Domain.Enums;

namespace AlertManagementAPI.Domain.Entities
{
    public class Alert
    {
        public Guid Id { get; init; }
        public string Message { get; set; } = null!;
        public AlertStatus Status { get; private set; }
        public string Area { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public Alert(string message, string area)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message cannot be empty.", nameof(message));

            if (string.IsNullOrWhiteSpace(area))
                throw new ArgumentException("Area must be specified.", nameof(area));

            Id = Guid.NewGuid();
            Message = message;
            Area = area;
            Status = AlertStatus.Draft;
            CreatedAt = DateTime.UtcNow;
        }

        public void Publish()
        {
            if (Status != AlertStatus.Draft)
                throw new InvalidOperationException("Only alerts with 'Draft' status can be published.");
            Status = AlertStatus.Published;
        }

        public void Cancel()
        {
            if (Status != AlertStatus.Published)
                throw new InvalidOperationException("Only alerts with 'Published' status can be canceled.");
            Status = AlertStatus.Cancelled;
        }
    }
}
