namespace Arckdan.Mayday.Api.Common;

public class ApiResponseWithData<T> : ApiResponse
{
    #region properties

    public T? Data { get; set; }

    #endregion
}
