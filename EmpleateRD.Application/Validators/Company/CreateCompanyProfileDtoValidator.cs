using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Application.Dtos.Company;
using FluentValidation;

namespace EmpleateRD.Application.Validators.Company
{
    public class CreateCompanyProfileDtoValidator : AbstractValidator<CreateCompanyProfileDto>
    {
        public CreateCompanyProfileDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre de la empresa es obligatorio")
                .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres");

            RuleFor(x => x.Address)
                .MaximumLength(250).WithMessage("La dirección no puede superar 250 caracteres");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("El teléfono no puede superar 20 caracteres");

            RuleFor(x => x.Website)
                .MaximumLength(150).WithMessage("El sitio web no puede superar 150 caracteres");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("La descripción no puede superar 1000 caracteres");
        }
    }
}
