using Arckdan.Mayday.Domain.Entities.Common;

namespace Arckdan.Mayday.Domain.Entities.Systems.AccessControl.Account;

public class AccountMainEntity : BaseEntity
{
    #region properties

    public string AccountMainUserLogin { get; set; } = string.Empty;
    public string AccountMainUserPassword { get; set; } = string.Empty;

    #endregion

    #region interface implementation



    #endregion
}
