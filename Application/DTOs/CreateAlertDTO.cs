namespace AlertManagementAPI.Application.DTOs
{
    public record CreateAlertDTO(
        string Message,
        string Area
    );
}
