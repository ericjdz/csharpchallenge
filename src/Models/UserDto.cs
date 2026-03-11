using System.Text.Json.Serialization;

namespace ApiAutomationChallenge.Models
{
    public class UserDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("company")]
        public CompanyDto Company { get; set; }
    }
}