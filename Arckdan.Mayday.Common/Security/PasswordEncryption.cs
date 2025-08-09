using Arckdan.Mayday.Common.Contract;

namespace Arckdan.Mayday.Common.Security;

public class PasswordEncryption : IPasswordEncryption
{
    #region methods

    /// <summary>
    /// Verifies a hashed password against a provided password.
    /// </summary>
    /// <param name="password">password to be encrypted by hash</param>
    /// <returns></returns>
    public string EncryptPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    /// <summary>
    /// Verifies a password against a hashed password.
    /// </summary>
    /// <param name="password">password to be encrypted by hash</param>
    /// <param name="hashedPassword">hashed password</param>
    /// <returns></returns>
    public bool VerifyEncryptedPassword(string password, string hashedPassword) => BCrypt.Net.BCrypt.Verify(password, hashedPassword);

    #endregion
}
