using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;

namespace _MvcTranslateWebApp.Services
{
    public class TranslateService
    {
        private readonly string key;
        private readonly string endpoint;
        private readonly string location;

        public TranslateService(string key, string endpoint, string location)
        {
            this.key = key;
            this.endpoint = endpoint;
            this.location = location;
        }


        public async Task<string> Translate(string textToTranslate, string targetLanguage)
        {

            // Input and output languages are defined as parameters.
            string route = $"/translate?api-version=3.0&from=en&to={targetLanguage}";
            object[] body = new object[] { new { Text = textToTranslate } };
            var requestBody = JsonConvert.SerializeObject(body);

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage())
            {
                // Build the request.
                request.Method = HttpMethod.Post;
                request.RequestUri = new Uri(endpoint + route);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                request.Headers.Add("Ocp-Apim-Subscription-Key", key);
                // location required if you're using a multi-service or regional (not global) resource.
                request.Headers.Add("Ocp-Apim-Subscription-Region", location);

                // Send the request and get response.
                HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false);

                return await response.Content.ReadAsStringAsync();
            }
        }
    }
}
