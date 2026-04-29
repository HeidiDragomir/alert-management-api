using AlertManagementAPI.Application.DTOs;
using AlertManagementAPI.Application.Interfaces;
using AlertManagementAPI.Domain.Entities;

namespace AlertManagementAPI.Application.Services
{
    public class AlertService
    {
        private readonly IAlertRepository _repository;
        public AlertService(IAlertRepository repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<AlertResponseDTO>> GetAllAlertsAsync()
        {
            var alerts = await _repository.GetAllAsync();
            return alerts.Select(AlertResponseDTO.FromEntity);
        }
        public async Task<AlertResponseDTO?> GetAlertByIdAsync(Guid id)
        {
            var alert = await _repository.GetByIdAsync(id);
            return alert != null ? AlertResponseDTO.FromEntity(alert) : null;
        }

        public async Task<AlertResponseDTO> CreateAlertAsync(CreateAlertDTO dto)
        {
            var alert = new Alert(dto.Message, dto.Area);
            await _repository.AddAsync(alert);

            return AlertResponseDTO.FromEntity(alert);
        }
        public async Task PublishAlertAsync(Guid id)
        {
            var alert = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Alert med ID {id} hittades inte.");

            var hasPublishedInArea = await _repository.AnyPublishedInAreaAsync(alert.Area);

            if (hasPublishedInArea)
            {
                throw new InvalidOperationException($"Det finns redan en aktiv publicerad alert för området: {alert.Area}");
            }


            alert.Publish();
            await _repository.UpdateAsync(alert);
        }
        public async Task CancelAlertAsync(Guid id)
        {
            var alert = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Alert med ID {id} hittades inte.");

            alert.Cancel();
            await _repository.UpdateAsync(alert);
        }
    }
}
