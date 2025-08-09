using Arckdan.Mayday.Common.Validation;
using FluentValidation;

namespace Arckdan.Mayday.Application.Handlers.Systems.LandingPage.Leads.Create;

public class CreateLeadsApplicationValidator : AbstractValidator<CreateLeadsApplicationCommand>
{
    #region constructors

    /// <summary>
    /// CreateLeadsApplicationValidator class constructor
    /// </summary>
    public CreateLeadsApplicationValidator()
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
