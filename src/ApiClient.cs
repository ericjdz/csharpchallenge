using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace ApiAutomationChallenge
{
    // This class encapsulates all HTTP request logic (single responsibility principle).
    public class ApiClient
    {
        // readonly means the field can only be assigned in the constructor.
        private readonly HttpClient _httpClient;

        // Constructor receives dependency from outside (dependency injection pattern).
        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Task<string> means this async method eventually returns a string.
        public async Task<string> GetAsync(string url)
        {
            // Awaiting async I/O prevents blocking the calling thread.
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            // Throws if status code is not 2xx, which surfaces API failures early.
            response.EnsureSuccessStatusCode();
            // Reads response body content as text.
            return await response.Content.ReadAsStringAsync();
        }
    }
}