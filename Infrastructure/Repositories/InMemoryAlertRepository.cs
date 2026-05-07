using AlertManagementAPI.Application.Interfaces;
using AlertManagementAPI.Domain.Entities;
using AlertManagementAPI.Domain.Enums;

namespace AlertManagementAPI.Infrastructure.Repositories
{
    public class InMemoryAlertRepository : IAlertRepository
    {
        private readonly List<Alert> _alerts = new List<Alert>();
        public Task<IEnumerable<Alert>> GetAllAsync() => Task.FromResult(_alerts.AsEnumerable());
        public Task<Alert?> GetByIdAsync(Guid id)
        {
            var alert = _alerts.FirstOrDefault(alert => alert.Id == id);
            return Task.FromResult(alert);
        }
        public Task<Alert> AddAsync(Alert alert)
        {
            _alerts.Add(alert);
            return Task.FromResult(alert);
        }

        public Task<bool> AnyPublishedInAreaAsync(string area)
        {
            var exists = _alerts.Any(alert =>
                alert.Area.ToLower() == area.ToLower() &&
                alert.Status == AlertStatus.Published);
            return Task.FromResult(exists);
        }

        public Task UpdateAsync(Alert alert)
        {
            var index = _alerts.FindIndex(a => a.Id == alert.Id);
            if (index == -1) throw new KeyNotFoundException($"Alert med ID {alert.Id} kunde inte hittas för uppdatering.");
            _alerts[index] = alert;
            return Task.CompletedTask;
        }
    }
}
