using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Application.Dtos.Postulation;
using FluentValidation;

namespace EmpleateRD.Application.Validators.Postulation
{
    public class CreatePostulationValidator : AbstractValidator<CreatePostulationDto>
    {
        public CreatePostulationValidator()
        {
            RuleFor(x => x.JobId).GreaterThan(0);
            RuleFor(x => x.CoverLetter).MaximumLength(1000);
        }
    }
}
