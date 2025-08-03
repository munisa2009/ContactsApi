using System.Net;

namespace ContactsApi.Exceptions
{
    public class CustomNotFoundException : Exception
    {
        public int StatusCode { get; } = (int)HttpStatusCode.NotFound;

        public CustomNotFoundException(string message) : base(message) { }
    }
}
