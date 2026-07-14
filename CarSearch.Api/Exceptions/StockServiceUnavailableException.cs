    namespace CarSearch.Api.Exceptions;

public class StockServiceUnavailableException : Exception
{
    public StockServiceUnavailableException()
    {
    }

    public StockServiceUnavailableException(string message)
        : base(message)
    {
    }

    public StockServiceUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}