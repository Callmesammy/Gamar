namespace Domain.Exceptions;

/// <summary>
/// Exception thrown when there is a conflict due to duplicate or existing resource.
/// </summary>
public class ConflictException : Exception
{
    /// <summary>
    /// Initializes a new instance of the ConflictException class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ConflictException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the ConflictException class with resource and property information.
    /// </summary>
    /// <param name="resourceName">The name of the resource.</param>
    /// <param name="propertyName">The name of the property causing the conflict.</param>
    /// <param name="value">The value that caused the conflict.</param>
    public ConflictException(string resourceName, string propertyName, object value)
        : base($"A {resourceName} with {propertyName} '{value}' already exists.")
    {
    }
}
