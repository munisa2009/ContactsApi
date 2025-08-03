using System.Net;

namespace ContactsApi.Exceptions
{
    public class CustomConflictException : Exception
    {
        public int StatusCode { get; } = (int)HttpStatusCode.Conflict;

        public CustomConflictException(string message) : base(message) { }
    }
}
