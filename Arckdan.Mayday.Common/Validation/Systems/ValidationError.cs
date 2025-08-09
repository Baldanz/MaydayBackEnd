using FluentValidation.Results;

namespace Arckdan.Mayday.Common.Validation.Systems;

public class ValidationError
{
    #region constructors

    public static explicit operator ValidationError(ValidationFailure validationFailure)
    {
        return new ValidationError
        {
            Message = validationFailure.ErrorMessage,
            Id = validationFailure.ErrorCode
        };
    }

    #endregion

    #region properties

    public string Id { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    #endregion
}