using EmpleateRD.Application.Dtos.Job;
using FluentValidation;

namespace EmpleateRD.Application.Validators.Job
{
    public class UpdateJobDtoValidator : AbstractValidator<UpdateJobDto>
    {
        public UpdateJobDtoValidator()
        {
            RuleFor(x => x.Title).MaximumLength(150).When(x => x.Title != null);
            RuleFor(x => x.Location).MaximumLength(100).When(x => x.Location != null);
            RuleFor(x => x.JobType).MaximumLength(50).When(x => x.JobType != null);
            RuleFor(x => x.Salary).MaximumLength(50).When(x => x.Salary != null);
        }
    }
}
