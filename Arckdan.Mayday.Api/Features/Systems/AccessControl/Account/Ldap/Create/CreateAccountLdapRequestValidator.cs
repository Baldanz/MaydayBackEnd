using Arckdan.Mayday.Common.Validation;
using FluentValidation;

namespace Arckdan.Mayday.Api.Features.Systems.AccessControl.Account.Ldap.Create;

public class CreateAccountLdapRequestValidator : AbstractValidator<CreateAccountLdapRequest>
{
    #region constructors

    /// <summary>
    /// CreateAccountLdapRequestValidator class constructor
    /// </summary>
    public CreateAccountLdapRequestValidator()
	{
        RuleFor(p => p.AccountLdapUserId)
            .NotEmpty()
            .WithMessage("Login de usuário Ldap é obrigatório.");

        RuleFor(p => p.AccountLdapUserName)
            .NotEmpty()
            .WithMessage("Nome de usuário Ldap é obrigatório.");

        RuleFor(p => p.AccountLdapUserSurname)
            .NotEmpty()
            .WithMessage("Sobrenome de usuário Ldap é obrigatório.");

        RuleFor(p => p.AccountLdapUserRole)
            .NotEmpty()
            .WithMessage("Perfil de usuário Ldap é obrigatório.");

        RuleFor(p => p.AccountLdapUserPassword)
            .NotEmpty()
            .WithMessage("Senha de usuário Ldap é obrigatória.")
            .SetValidator(new PasswordValidator());

        RuleFor(p => p.AccountLdapUserPasswordConfirm)
            .NotEmpty()
            .WithMessage("Confirmação da senha de usuário Ldap é obrigatória.")
            .SetValidator(new PasswordValidator());
    }

    #endregion
}
