using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MvcTranslateWebApp.Services
{
    public record TranslationResult(string TranslatedText, string? DetectedLanguage);

    public class TranslateService
    {
        private readonly string? _subscriptionKey;
        private readonly string? _endpoint;
        private readonly string? _region;

        private static readonly HttpClient _http = new();

        public TranslateService(string? subscriptionKey, string? endpoint, string? region)
        {
            _subscriptionKey = subscriptionKey;
            _endpoint        = endpoint?.TrimEnd('/');
            _region          = region;
        }

        /// <summary>
        /// Translates <paramref name="text"/> to <paramref name="targetLanguage"/>.
        /// When <paramref name="sourceLanguage"/> is null the API auto-detects the source.
        /// </summary>
        public async Task<TranslationResult> TranslateAsync(
            string text,
            string targetLanguage,
            string? sourceLanguage = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_subscriptionKey))
                throw new InvalidOperationException("TranslateService:SubscriptionKey is not configured.");

            if (string.IsNullOrWhiteSpace(_endpoint))
                throw new InvalidOperationException("TranslateService:Endpoint is not configured.");

            // Build URL
            var url = new StringBuilder($"{_endpoint}/translate?api-version=3.0&to={Uri.EscapeDataString(targetLanguage)}");
            if (!string.IsNullOrWhiteSpace(sourceLanguage))
                url.Append($"&from={Uri.EscapeDataString(sourceLanguage)}");

            // Build request body
            var body = JsonSerializer.Serialize(new[] { new { Text = text } });
            using var request = new HttpRequestMessage(HttpMethod.Post, url.ToString())
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            if (!string.IsNullOrWhiteSpace(_region))
                request.Headers.Add("Ocp-Apim-Subscription-Region", _region);

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Send
            using var response = await _http.SendAsync(request, cancellationToken);
            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Azure Translator returned {(int)response.StatusCode}: {json}");

            // Parse
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement[0];

            var translated = root
                .GetProperty("translations")[0]
                .GetProperty("text")
                .GetString() ?? string.Empty;

            string? detected = null;
            if (root.TryGetProperty("detectedLanguage", out var det))
                detected = det.GetProperty("language").GetString();

            return new TranslationResult(translated, detected);
        }
    }
}
