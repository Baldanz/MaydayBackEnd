using Arckdan.Mayday.Common.Validation.Systems;
using FluentValidation;
using System.Text.RegularExpressions;

namespace Arckdan.Mayday.Common.Validation
{
    public class ContactsValidator : AbstractValidator<string>
    {
        #region attributes

        private const string regExForEmail = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        private const string regExForWhatsApp = @"^\+?[1-9]\d{1,14}$";

        #endregion

        #region constructors

        /// <summary>
        /// ContactsValidator class constructor
        /// </summary>
        public ContactsValidator()
        {
            RuleFor(content => content)
                .NotEmpty()
                .Must(ValidEmailOrWhatsApp).WithMessage(GenerateMessageForWhatsApp)
                .Must(NotExceedMaxLength).WithMessage(MaxLengthMessage);
        }

        #endregion

        #region methods

        /// <summary>
        /// Generates a message for WhatsApp validation based on the content provided.
        /// </summary>
        /// <param name="content">content base on value informed</param>
        /// <returns>return the message for empty content validation</returns>
        private string GenerateMessageForWhatsApp(string content)
        {
            string message = string.Empty;

            if (string.IsNullOrEmpty(content))
            {
                if (!IsEmail(content))
                    message = "Campo e-mail é obrigatório.";

                if (!IsPhone(content))
                    message = "Campo WhatsApp é obrigatório.";
            }
            return message;
        }

        /// <summary>
        /// validation for email or WhatsApp number.
        /// </summary>
        /// <param name="content">content base on value informed</param>
        /// <returns>returns the validation for the content value informed</returns>
        private bool ValidEmailOrWhatsApp(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return false;

            return IsEmail(content) || IsPhone(content);
        }

        /// <summary>
        /// Validates if the content does not exceed the maximum length for email or WhatsApp number.
        /// </summary>
        /// <param name="content">content base on value informed</param>
        /// <returns>returns the maximum length base on content value informed</returns>
        private bool NotExceedMaxLength(string content)
        {
            var isValidContent = false;
            if (IsEmail(content))
                isValidContent = content.Length <= 100;

            if (IsPhone(content))
                isValidContent = content.Length.Equals(11);

            return isValidContent;
        }

        /// <summary>
        /// Generates a message indicating the maximum length allowed for the inserted value based on its type (email or WhatsApp).
        /// </summary>
        /// <param name="contentForInsertedValue">content for informed value</param>
        /// <returns>returns the message based on max length for each value informed</returns>
        private string MaxLengthMessage(string contentForInsertedValue)
        {
            if (IsEmail(contentForInsertedValue))
                return "O e-mail deve ter no máximo 100 caracteres.";

            else if (IsPhone(contentForInsertedValue))
                return "O número de WhatsApp deve, ter no máximo, 11 dígitos.";

            else
                return "Identificador inválido.";
        }

        /// <summary>
        /// Checks if the provided content is a valid email address based on a regular expression.
        /// </summary>
        /// <param name="contentForInsertedValue">content for informed value</param>
        /// <returns>returns the validation of informed e-mail address</returns>
        private bool IsEmail(string contentForInsertedValue)
            => Regex.IsMatch(contentForInsertedValue, regExForEmail);

        /// <summary>
        /// Checks if the provided content is a valid WhatsApp number based on a regular expression.
        /// </summary>
        /// <param name="contentForInsertedValue">content for informed value</param>
        /// <returns>returns the validation of informed e-mail address</returns>
        private bool IsPhone(string contentForInsertedValue)
            => Regex.IsMatch(contentForInsertedValue, regExForWhatsApp);

        #endregion
    }
}
