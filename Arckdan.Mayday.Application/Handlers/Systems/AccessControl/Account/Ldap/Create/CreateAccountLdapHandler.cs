using Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;
using Arckdan.Mayday.Domain.Ports.Repositories.Sql;
using Arckdan.Mayday.Services.Contract;
using AutoMapper;
using MediatR;

namespace Arckdan.Mayday.Application.Handlers.Systems.AccessControl.Account.Ldap.Create;

public class CreateAccountLdapHandler : IRequestHandler<CreateAccountLdapCommand, CreateAccountLdapResult>
{
    #region attributes

    private readonly IMapper _mapper;
    private readonly ICommand<AccountLdapEntity> _command;
    private readonly IAccountLdapService _service;

    #endregion

    #region constructors

    /// <summary>
    /// CreateAccountLdapHandler class constructor
    /// </summary>
    /// <param name="mapper">mapps the entities</param>
    /// <param name="command">prepare the commands to create record</param>
    /// <param name="service">prepare the service to create the ldap account</param>
    public CreateAccountLdapHandler(
        IMapper mapper,
        ICommand<AccountLdapEntity> command,
        IAccountLdapService service)
    {
        _mapper = mapper;
        _command = command;
        _service = service;
    }

    #endregion

    #region methods

    public async Task<CreateAccountLdapResult> Handle(CreateAccountLdapCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreateAccountLdapValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        var accountLadp = _mapper.Map<AccountLdapEntity>(validationResult);

        await _service.CreateAccountLdap(accountLadp, cancellationToken);

        var userExists = await _service.UserExistsAsync(request.AccountLdapUserId, cancellationToken);
        var userResult = new CreateAccountLdapResult();

        foreach (var user in userExists)
        {
            if (user.Key == "uidNumber")
                userResult.Id = Guid.Parse(user.Value);            
            
            else if (user.Key == "cn")
                userResult.AccountLdapUserName = user.Value;
            
            else if (user.Key == "uid")
                userResult.AccountLdapUserId = user.Value;
            
            else if (user.Key == "title")
                userResult.AccountLdapUserRole = user.Value;
        }

        return userResult;
    }

    #endregion
}