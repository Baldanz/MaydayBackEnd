using Arckdan.Mayday.Api.Common;
using Arckdan.Mayday.Api.Features.Systems.AccessControl.Account.Ldap.Create;
using Arckdan.Mayday.Application.Handlers.Systems.AccessControl.Account.Ldap.Create;
using Arckdan.Mayday.Common.Validation.Systems;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arckdan.Mayday.Api.Controllers.Systems.AccessControl.Account.Ldap;

[Route("api/v1/ladp")]
[ApiController]
public class LdapController : BaseController
{
    #region attributes

    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly ILogger<LdapController> _logger;

    #endregion

    #region constructors

    /// <summary>
    /// LdapController class constructor
    /// </summary>
    /// <param name="mediator">mediator instance</param>
    /// <param name="mapper">AutoMapper instance</param>
    /// <param name="logger">Logger instance</param>
    public LdapController(IMediator mediator,
        IMapper mapper,
        ILogger<LdapController> logger)
    {
        _mediator = mediator;
        _mapper = mapper;
        _logger = logger;
    }

    #endregion

    #region methods

    [HttpPost]
    [Route("create")]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateAccountLdapRequest>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateLdapAsync([FromBody] CreateAccountLdapRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating a record of ldap authentication");

        var validator = new CreateAccountLdapRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid) {

            _logger.LogWarning("Validation failed for CreateLdapRequest: {Errors}", validationResult.Errors);

            var validationError = validationResult.Errors
                .Select(e => new ValidationError
                {
                    Message = e.ErrorMessage,
                    Id = "999"
                });

            return BadRequest(new ApiResponse
            {
                Success = false,
                Errors = validationError
            });
        } else
        {
            var command = _mapper.Map<CreateAccountLdapCommand>(request);
            var response = await _mediator.Send(command, cancellationToken);

            _logger.LogInformation("Leads application created successfully with ID: {Id}", response.Id);

            return Created(string.Empty, new ApiResponseWithData<CreateAccountLdapResponse>
            {
                Success = true,
                Message = $"Usuário {response.AccountLdapUserName } cadastrado com sucesso!",
                Data = _mapper.Map<CreateAccountLdapResponse>(response)
            });
        }
    }

    #endregion
}