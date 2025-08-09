using Arckdan.Mayday.Common.Validation;
using FluentValidation;

namespace Arckdan.Mayday.Api.Features.Systems.LandingPage.Leads.Create
{
    public class CreateLeadsApplicationRequestValidator : AbstractValidator<CreateLeadsApplicationRequest>
    {
        #region constructors

        /// <summary>
        /// CreateLeadsApplicationRequestValidator class constructor
        /// </summary>
        public CreateLeadsApplicationRequestValidator()
        {
            RuleFor(p => p.LeadApplicationName)
                .NotEmpty()
                .WithMessage("Nome é obrigatório");

            RuleFor(p => p.LeadApplicationSurname)
                .NotEmpty()
                .WithMessage("Sobrenome é obrigatório");

            RuleFor(p => p.LeadApplicationWhatsApp.ToString())
                .SetValidator(new ContactsValidator());
        }

        #endregion
    }
}
