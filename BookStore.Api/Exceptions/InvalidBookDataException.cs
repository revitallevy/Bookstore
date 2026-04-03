namespace BookStore.Api.Exceptions
{
    public class InvalidBookDataException : Exception
    {
        public InvalidBookDataException(string message) : base(message) { }
    }
}
