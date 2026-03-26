using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using TeleBot_finish.Repositories.Interfaces;
using TeleBot_finish.Repositories.Models;
using TeleBot_finish.settings;

namespace TeleBot_finish.Repositories.Implementations
{
    public class HttpChatApiClient : IChatApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ChatApiSettings _options;

        public HttpChatApiClient(HttpClient httpClient, IOptions<ChatApiSettings> options)
        {
            _httpClient = httpClient;
            _options = options.Value;

            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        }

        public async Task<string> SendMessageAsync(string userMessage)
        {
            var payload = new OpenApiRequest()
            {
                Model = _options.DefaultModel,
                Messages = new List<OpenApiResponse.Message> { new() { Role = "user", Content = userMessage } },
                MaxTokens = 1000
            };

            var response = await _httpClient.PostAsJsonAsync("", payload);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<OpenApiResponse?>();
            if (body?.Choices != null && body.Choices.Length > 0)
            {
                return body.Choices[0].Message.Content;
            }

            return await response.Content.ReadAsStringAsync();
        }
    }
}
