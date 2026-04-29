using AlertManagementAPI.Domain.Entities;

namespace AlertManagementAPI.Application.Interfaces
{
    public interface IAlertRepository
    {
        Task<IEnumerable<Alert>> GetAllAsync();
        Task<Alert?> GetByIdAsync(Guid id);
        Task<Alert> AddAsync(Alert alert);
        Task<bool> AnyPublishedInAreaAsync(string area);
        Task UpdateAsync(Alert alert);
    }
}
