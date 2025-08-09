using Arckdan.Mayday.Common.Validation;
using FluentValidation;

namespace Arckdan.Mayday.Application.Handlers.Systems.AccessControl.Account.Ldap.Create;

public class CreateAccountLdapValidator : AbstractValidator<CreateAccountLdapCommand>
{
    #region constructors

    /// <summary>
    /// CreateAccountLdapValidator class constructor
    /// </summary>
    public CreateAccountLdapValidator()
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
    }

	#endregion
}