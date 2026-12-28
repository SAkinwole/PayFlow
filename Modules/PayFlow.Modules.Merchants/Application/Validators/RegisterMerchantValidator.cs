using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using PayFlow.Modules.Merchants.Application.Commands;

namespace PayFlow.Modules.Merchants.Application.Validators;

public sealed class RegisterMerchantValidator
{
    public IReadOnlyCollection<string> Validate(RegisterMerchantCommand command)
    {
        var errors = new List<string>();

        ValidateRequired(command.FirstName, "First name", 100, errors);
        ValidateRequired(command.LastName, "Last name", 100, errors);
        ValidateRequired(command.BusinessName, "Business name", 200, errors);
        ValidateRequired(command.Email, "Email", 256, errors);
        ValidateRequired(command.OfficialEmail, "Official email", 256, errors);
        ValidateRequired(command.OfficialPhone, "Official phone", 25, errors);
        ValidateRequired(command.BusinessAddress, "Business address", 500, errors);

        ValidateEmail(command.Email, "Email", errors);
        ValidateEmail(command.OfficialEmail, "Official email", errors);

        if (string.IsNullOrWhiteSpace(command.Password))
        {
            errors.Add("Password is required.");
        }
        else if (command.Password.Length < 12)
        {
            errors.Add("Password must contain at least 12 characters.");
        }
        else if (command.Password.Length > 128)
        {
            errors.Add("Password cannot exceed 128 characters.");
        }

        if (!string.IsNullOrWhiteSpace(command.BusinessName) &&
            command.BusinessName.Trim().Length < 2)
        {
            errors.Add("Business name must contain at least 2 characters.");
        }

        if (!string.IsNullOrWhiteSpace(command.OfficialPhone))
        {
            var phone = command.OfficialPhone.Trim();

            var validCharacters = Regex.IsMatch(
                phone,
                @"^\+?[0-9\s().-]+$");

            var digitCount = phone.Count(char.IsDigit);

            if (!validCharacters || digitCount is < 7 or > 15)
            {
                errors.Add("Official phone number must contain 7 to 15 digits and use a valid phone number format.");
            }
        }

        if (command.Description?.Length > 1000)
        {
            errors.Add("Business description cannot exceed 1000 characters.");
        }

        return errors;
    }

    private static void ValidateRequired(string? value, string fieldName, int maxLength, ICollection<string> errors)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"{fieldName} is required.");
            return;
        }

        if (value.Trim().Length > maxLength)
        {
            errors.Add($"{fieldName} cannot exceed {maxLength} characters.");
        }
    }

    private static void ValidateEmail(string? email, string fieldName, ICollection<string> errors)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        if (!new EmailAddressAttribute().IsValid(email.Trim()))
        {
            errors.Add($"{fieldName} must be a valid email address.");
        }
    }
}