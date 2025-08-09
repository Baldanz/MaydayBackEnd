using Arckdan.Mayday.Common.Validation.Systems;

namespace Arckdan.Mayday.Api.Common;

public class ApiResponse
{
    #region properties

    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IEnumerable<ValidationError> Errors { get; set; } = [];

    #endregion
}
