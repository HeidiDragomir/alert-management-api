using AlertManagementAPI.Domain.Entities;

namespace AlertManagementAPI.Application.DTOs
{
    public record AlertResponseDTO(
        Guid Id,
        string Message,
        string Area,
        string Status,
        DateTime CreatedAt
    )
    {
        public static AlertResponseDTO FromEntity(Alert entity) => new(
            entity.Id,
            entity.Message,
            entity.Area,
            entity.Status.ToString(),
            entity.CreatedAt
        );
    }
}
