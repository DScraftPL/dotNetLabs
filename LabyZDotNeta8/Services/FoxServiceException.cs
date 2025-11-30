namespace LabyZDotNeta8.Exceptions
{
    public class FoxServiceException : Exception
    {
        public FoxServiceException(string message) : base(message)
        {
        }

        public FoxServiceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}