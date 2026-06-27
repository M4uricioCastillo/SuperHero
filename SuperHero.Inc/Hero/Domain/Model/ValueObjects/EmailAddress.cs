using System.Text.RegularExpressions;
namespace SuperHero.Inc.Hero.Domain.Model.ValueObjects;

/// <summary>
/// Common Value Object representing a validated email address structure.
/// </summary>
/// <remarks>
/// Author: Tu Nombre y Apellidos
/// </remarks>
public record EmailAddress
{
    public string Address { get; init; }

    /// <summary>
    /// Initializes and validates a new instance of the <see cref="EmailAddress"/> record.
    /// </summary>
    /// <param name="address">The text representation of the email address.</param>
    /// <exception cref="ArgumentException">Thrown when the email is empty, exceeds 50 characters, or has an invalid format.</exception>
    public EmailAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Email address cannot be empty.");

        if (address.Length > 50)
            throw new ArgumentException("Email address cannot exceed 50 characters.");

        // Simple standard email regex pattern
        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        if (!emailRegex.IsMatch(address))
            throw new ArgumentException("Provided string is not a valid email address format.");

        Address = address;
    }

    /// <summary>
    /// Empty constructor for Entity Framework core serialization compatibility.
    /// </summary>
    protected EmailAddress()
    {
        Address = string.Empty;
    }
}