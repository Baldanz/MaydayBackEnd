namespace Arckdan.Mayday.Common.Contract;

public interface IPasswordEncryption
{
    #region methods

    string EncryptPassword(string password);
    bool VerifyEncryptedPassword(string password, string hashedPassword);

    #endregion
}
