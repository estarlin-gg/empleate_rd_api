using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Application.Dtos.Candidate;
using FluentValidation;

namespace EmpleateRD.Application.Validators
{
    public class CreateCandidateProfileValidator
      : AbstractValidator<CreateCandidateProfileDto>
    {
        public CreateCandidateProfileValidator()
        {
            //RuleFor(x => x.UserId)
            //    .NotEmpty();

            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MinimumLength(2);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MinimumLength(2);

            RuleFor(x => x.Phone)
                .Matches(@"^\+?[0-9]{8,15}$")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.Summary)
                .MaximumLength(500);

            RuleFor(x => x.Skills)
                .Must(s => s == null || s.Count <= 20)
                .WithMessage("Máximo 20 habilidades permitidas.");
        }
    }
}
