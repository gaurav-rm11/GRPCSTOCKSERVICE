namespace CarSearch.Api.Exceptions;

public class InvalidSearchRequestException : Exception
{
    public InvalidSearchRequestException()
    {
    }

    public InvalidSearchRequestException(string message)
        : base(message)
    {
    }

    public InvalidSearchRequestException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}