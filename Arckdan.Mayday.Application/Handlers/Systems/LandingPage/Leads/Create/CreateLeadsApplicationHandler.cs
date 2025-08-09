using Arckdan.Mayday.Domain.Entities.Systems.LandingPage.Leads;
using Arckdan.Mayday.Domain.Ports.Repositories.Sql;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Arckdan.Mayday.Application.Handlers.Systems.LandingPage.Leads.Create;

public class CreateLeadsApplicationHandler : IRequestHandler<CreateLeadsApplicationCommand, CreateLeadsApplicationResult>
{
    #region attributes

    private readonly IMapper _mapper;
    private readonly ICommand<LeadsApplicationEntity> _command;

    #endregion

    #region constructors

    /// <summary>
    /// CreateLeadsApplicationHandler class constructor
    /// </summary>
    /// <param name="mapper">mapps the entities</param>
    /// <param name="command">prepare the commands to create record</param>
    public CreateLeadsApplicationHandler(IMapper mapper,
        ICommand<LeadsApplicationEntity> command)
    {
        _mapper = mapper;
        _command = command;
    }

    #endregion

    #region methods

    /// <summary>
    /// Handle method to process the CreateLeadsApplicationCommand and return a CreateLeadsApplicationResult
    /// </summary>
    /// <param name="command">command for leads application record creation</param>
    /// <param name="cancellationToken">notification of exception to cancel the process</param>
    /// <returns>returns the created record for leads application</returns>
    /// <exception cref="ValidationException"></exception>
    public async Task<CreateLeadsApplicationResult> Handle(CreateLeadsApplicationCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateLeadsApplicationValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var leadsApplication = _mapper.Map<LeadsApplicationEntity>(command);
        var leadsApplicationCreateResult = await _command.CreateAsync(leadsApplication, cancellationToken);

        return _mapper.Map<CreateLeadsApplicationResult>(leadsApplicationCreateResult);
    }

    #endregion
}