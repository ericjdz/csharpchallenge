using System.Text.Json.Serialization;

namespace ApiAutomationChallenge.Models
{
    // Small focused DTO representing only the company fields this app needs.
    public class CompanyDto
    {
        // Binds JSON "name" to this C# property during deserialization.
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}