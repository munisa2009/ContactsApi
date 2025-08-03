using System.Net;

namespace ContactsApi.Exceptions
{
    public class CustomBadRequestException : Exception
    {
        public int StatusCode { get; } = (int)HttpStatusCode.BadRequest;

        public CustomBadRequestException(string message) : base(message) { }
    }
}
