using AlertManagementAPI.Application.Interfaces;
using AlertManagementAPI.Domain.Entities;
using AlertManagementAPI.Domain.Enums;
using AlertManagementAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AlertManagementAPI.Infrastructure.Repositories
{
    public class PostgresAlertRepository : IAlertRepository
    {
        private readonly ApplicationDbContext _context;

        public PostgresAlertRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Alert>> GetAllAsync() =>
            await _context.Alerts.ToListAsync();

        public async Task<Alert?> GetByIdAsync(Guid id) =>
            await _context.Alerts.FindAsync(id);

        public async Task<Alert> AddAsync(Alert alert)
        {
            _context.Alerts.Add(alert);
            await _context.SaveChangesAsync();
            return alert;
        }

        public async Task<bool> AnyPublishedInAreaAsync(string area) =>
            await _context.Alerts
                .AnyAsync(alert => 
                    alert.Area.ToLower() == area.ToLower() && 
                    alert.Status == AlertStatus.Published);


        public async Task UpdateAsync(Alert alert)
        {
            _context.Entry(alert).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
