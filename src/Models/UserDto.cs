using System.Text.Json.Serialization;

namespace ApiAutomationChallenge.Models
{
    // DTO (Data Transfer Object): a shape used to move data across boundaries.
    public class UserDto
    {
        // Attribute maps this property to the JSON field name "id".
        [JsonPropertyName("id")]
        // Auto-property syntax: compiler generates backing field.
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        // Nested DTO for hierarchical JSON objects.
        [JsonPropertyName("company")]
        public CompanyDto Company { get; set; }
    }
}