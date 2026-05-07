using AlertManagementAPI.Application.DTOs;
using FluentValidation;

namespace AlertManagementAPI.Application.Validators
{
    public class CreateAlertValidator : AbstractValidator<CreateAlertDTO>
    {
        public CreateAlertValidator()
        {
            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("Message cannot be empty.")
                .MaximumLength(1000).WithMessage("Message cannot exceed 1000 characters.");

            RuleFor(x => x.Area)
                .NotEmpty().WithMessage("Area is required.")
                .MaximumLength(200).WithMessage("Area name is too long.");
        }
    }
}
