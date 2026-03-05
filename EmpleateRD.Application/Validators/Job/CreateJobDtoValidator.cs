using EmpleateRD.Application.Dtos.Job;
using FluentValidation;

namespace EmpleateRD.Application.Validators.Job
{
    public class CreateJobDtoValidator : AbstractValidator<CreateJobDto>
    {
        public CreateJobDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.Requirements).NotEmpty();
            RuleFor(x => x.Location).MaximumLength(100);
            RuleFor(x => x.JobType).MaximumLength(50);
            RuleFor(x => x.Salary).MaximumLength(50);
        }
    }

}
