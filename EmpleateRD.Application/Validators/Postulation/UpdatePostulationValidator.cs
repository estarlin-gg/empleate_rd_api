using EmpleateRD.Application.Dtos.Postulation;
using FluentValidation;

namespace EmpleateRD.Application.Validators.Postulation
{
    public class UpdatePostulationValidator : AbstractValidator<UpdatePostulationDto>
    {
        public UpdatePostulationValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.CoverLetter).MaximumLength(1000);
            RuleFor(x => x.Status).Must(status =>
                status == null || status == "Pending" || status == "Accepted" || status == "Rejected");
        }
    }
}
