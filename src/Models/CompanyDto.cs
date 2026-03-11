using System.Text.Json.Serialization;

namespace ApiAutomationChallenge.Models
{
    public class CompanyDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}