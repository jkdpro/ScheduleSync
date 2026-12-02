using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using ScheduleSync.Infrastructure.Tristar.Models;

namespace ScheduleSync.Infrastructure.Tristar
{
    public sealed class TristarApiClient
    {
        private static readonly HttpClient SharedHttpClient = new HttpClient();
        private static readonly Uri DefaultStopsEndpoint = new Uri("https://api.zdiz.gdynia.pl/pt/stops");

        private readonly HttpClient _httpClient;
        private readonly Uri _stopsEndpoint;

        public TristarApiClient()
            : this(SharedHttpClient, DefaultStopsEndpoint)
        {
        }

        public TristarApiClient(HttpClient httpClient, Uri stopsEndpoint)
        {
            if (httpClient == null)
            {
                throw new ArgumentNullException("httpClient");
            }

            if (stopsEndpoint == null)
            {
                throw new ArgumentNullException("stopsEndpoint");
            }

            if (!stopsEndpoint.IsAbsoluteUri)
            {
                throw new ArgumentException("The stops endpoint must be an absolute URI.", "stopsEndpoint");
            }

            _httpClient = httpClient;
            _stopsEndpoint = stopsEndpoint;
        }

        public Uri StopsEndpoint
        {
            get { return _stopsEndpoint; }
        }

        public async Task<IList<TristarDtoStop>> GetStopsAsync()
        {
            using (HttpResponseMessage response = await _httpClient.GetAsync(_stopsEndpoint).ConfigureAwait(false))
            {
                string responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    throw new TristarApiException(_stopsEndpoint, response.StatusCode, response.ReasonPhrase, responseBody);
                }

                using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(responseBody)))
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<TristarDtoStop>));
                    List<TristarDtoStop> stops = serializer.ReadObject(stream) as List<TristarDtoStop>;
                    if (stops == null)
                    {
                        throw new SerializationException("The Tristar stops response was not a JSON array.");
                    }

                    return stops;
                }
            }
        }
    }
}
