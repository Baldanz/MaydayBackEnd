using Arckdan.Mayday.Api.Common;
using Arckdan.Mayday.Api.Features.Systems.LandingPage.Leads.Create;
using Arckdan.Mayday.Application.Handlers.Systems.LandingPage.Leads.Create;
using Arckdan.Mayday.Common.Validation.Systems;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arckdan.Mayday.Api.Controllers.Systems.LandingPage.Leads;

[Route("api/v1/leadsapplication")]
[ApiController]
public class LeadsApplicationController : BaseController
{
    #region attributes

    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly ILogger<LeadsApplicationController> _logger;

    #endregion

    #region constructors

    /// <summary>
    /// LeadsApplicationController class constructor
    /// </summary>
    /// <param name="mediator">mediator instance</param>
    /// <param name="mapper">AutoMapper instance</param>
    /// <param name="logger">Logger instance</param>
    public LeadsApplicationController(
        IMediator mediator,
        IMapper mapper,
        ILogger<LeadsApplicationController> logger)
    {
        _mediator = mediator;
        _mapper = mapper;
        _logger = logger;
    }

    #endregion

    #region methods

    [HttpPost]
    [Route("create")]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateLeadsApplicationResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateLeadsAsync([FromBody] CreateLeadsApplicationRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating a record of leads application");

        var validator = new CreateLeadsApplicationRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid) {

            _logger.LogWarning("Validation failed for CreateLeadsApplicationRequest: {Errors}", validationResult.Errors);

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
        } else {

            var command = _mapper.Map<CreateLeadsApplicationCommand>(request);
            var response = await _mediator.Send(command, cancellationToken);

            _logger.LogInformation("Leads application created successfully with ID: {Id}", response.Id);

            return Created(string.Empty, new ApiResponseWithData<CreateLeadsApplicationResponse>
            {
                Success = true,
                Message = $"Prezao(a) { response.LeadApplicationName }, obrigado pelo interesse em conhecer nossa solução. \\n Aguarde o noss contato. \\n Atenciosamente, \\n Comunidade Mayday!",
                Data = _mapper.Map<CreateLeadsApplicationResponse>(response)
            });
        }
    }

    #endregion
}
