using System;
using System.Net;

namespace ScheduleSync.Infrastructure.Tristar
{
    public sealed class TristarApiException : Exception
    {
        public TristarApiException(Uri requestUri, HttpStatusCode statusCode, string reasonPhrase, string responseBody)
            : base("The Tristar API returned HTTP " + (int)statusCode + " " + reasonPhrase + ".")
        {
            RequestUri = requestUri;
            StatusCode = statusCode;
            ReasonPhrase = reasonPhrase;
            ResponseBody = responseBody;
        }

        public Uri RequestUri { get; private set; }

        public HttpStatusCode StatusCode { get; private set; }

        public string ReasonPhrase { get; private set; }

        public string ResponseBody { get; private set; }
    }
}
