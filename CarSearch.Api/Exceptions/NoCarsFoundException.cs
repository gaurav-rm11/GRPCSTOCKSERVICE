namespace CarSearch.Api.Exceptions;

public class NoCarsFoundException : Exception
{
    public NoCarsFoundException()
    {
    }

    public NoCarsFoundException(string message)
        : base(message)
    {
    }

    public NoCarsFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}