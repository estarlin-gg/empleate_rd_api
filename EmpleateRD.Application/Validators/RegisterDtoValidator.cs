using EmpleateRD.Application.Dtos.Auth;
using FluentValidation;

namespace EmpleateRD.Application.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .Matches("[A-Z]").WithMessage("Debe contener una mayúscula")
                .Matches("[a-z]").WithMessage("Debe contener una minúscula")
                .Matches("[0-9]").WithMessage("Debe contener un número");

        }
    }
}
