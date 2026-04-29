using AlertManagementAPI.Domain.Enums;

namespace AlertManagementAPI.Domain.Entities
{
    public class Alert
    {
        public Guid Id { get; init; }
        public string Message { get; set; } = string.Empty;
        public AlertStatus Status { get; private set; }
        public string Area { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public Alert(string message, string area)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Meddelande får inte vara tomt.", nameof(message));

            if (string.IsNullOrWhiteSpace(area))
                throw new ArgumentException("Område måste anges.", nameof(area));

            Id = Guid.NewGuid();
            Message = message;
            Area = area;
            Status = AlertStatus.Draft;
            CreatedAt = DateTime.UtcNow;
        }

        public void Publish()
        {
            if (Status != AlertStatus.Draft)
                throw new InvalidOperationException("Endast alerts med status Draft kan publiceras.");
            Status = AlertStatus.Published;
        }

        public void Cancel()
        {
            if (Status != AlertStatus.Published)
                throw new InvalidOperationException("Endast alerts med status Published kan avbrytas.");
            Status = AlertStatus.Cancelled;
        }
    }
}
