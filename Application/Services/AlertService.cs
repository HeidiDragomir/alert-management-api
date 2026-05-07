using AlertManagementAPI.Application.DTOs;
using AlertManagementAPI.Application.Interfaces;
using AlertManagementAPI.Domain.Entities;
using AlertManagementAPI.Infrastructure.SignalR;
using AlertManagementAPI.Infrastructure.Observability;
using Microsoft.AspNetCore.SignalR;

namespace AlertManagementAPI.Application.Services
{
    public class AlertService
    {
        private readonly IAlertRepository _repository;
        private readonly ILogger<AlertService> _logger;
        private readonly IHubContext<AlertHub> _hubContext;

        public AlertService(
            IAlertRepository repository, 
            ILogger<AlertService> logger, 
            IHubContext<AlertHub> hubContext)
        {
            _repository = repository;
            _logger = logger;
            _hubContext = hubContext;
        }
        public async Task<IEnumerable<AlertResponseDTO>> GetAllAlertsAsync()
        {
            var alerts = await _repository.GetAllAsync();
            return alerts.Select(AlertResponseDTO.FromEntity);
        }
        public async Task<AlertResponseDTO?> GetAlertByIdAsync(Guid id)
        {
            var alert = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Alert with ID {id} not found.");
            return AlertResponseDTO.FromEntity(alert);
        }

        public async Task<AlertResponseDTO> CreateAlertAsync(CreateAlertDTO dto)
        {
            var alert = new Alert(dto.Message, dto.Area);
            await _repository.AddAsync(alert);

            AlertMetrics.AlertsCreated
                .WithLabels(alert.Area)
                .Inc();

            _logger.LogInformation("{Event} {@Details}", "AlertCreated", new
            {
                AlertId = alert.Id,
                Area = alert.Area,
                Status = alert.Status.ToString()
            });

            await _hubContext.Clients.All.SendAsync("alert_created", new
            {
                Id = alert.Id,
                Area = alert.Area,
                Message = alert.Message,
                Status = alert.Status.ToString()
            });

            return AlertResponseDTO.FromEntity(alert);
        }
        public async Task PublishAlertAsync(Guid id)
        {
            var alert = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Alert with ID {id} not found.");

            var hasPublishedInArea = await _repository.AnyPublishedInAreaAsync(alert.Area);

            if (hasPublishedInArea)
            {
                AlertMetrics.AlertsPublishRejected
                    .WithLabels(alert.Area)
                    .Inc();

                _logger.LogWarning("{Event} {@Details}", "AlertPublishRejected", new
                {
                    AlertId = id,
                    Area = alert.Area,
                    Reason = "Area already has an active published alert."
                });

                throw new InvalidOperationException($"Area '{alert.Area}' already has an active published alert.");
            }


            alert.Publish();
            await _repository.UpdateAsync(alert);

            AlertMetrics.AlertsPublished
                .WithLabels(alert.Area)
                .Inc();

            _logger.LogInformation("{Event} {@Details}", "AlertPublished", new
            {
                AlertId = alert.Id,
                Area = alert.Area,
                Status = alert.Status.ToString()
            });

            await _hubContext.Clients.All.SendAsync("alert_published", new
            {
                Id = alert.Id,
                Area = alert.Area,
                Message = alert.Message,
                Status = alert.Status.ToString()
            });
        }
        public async Task CancelAlertAsync(Guid id)
        {
            var alert = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Alert with ID {id} not found.");

            alert.Cancel();
            await _repository.UpdateAsync(alert);

            AlertMetrics.AlertsCancelled
                .WithLabels(alert.Area)
                .Inc();

            _logger.LogInformation("{Event} {@Details}", "AlertCancelled", new
            {
                AlertId = alert.Id,
                Area = alert.Area,
                Status = alert.Status.ToString()
            });

            await _hubContext.Clients.All.SendAsync("alert_cancelled", new
            {
                Id = alert.Id,
                Area = alert.Area,
                Message = alert.Message,
                Status = alert.Status.ToString()
            });
        }
    }
}
