using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ApiAutomationChallenge.Models;
using ApiAutomationChallenge.Services;

namespace ApiAutomationChallenge
{
    // Program is the application entry point class.
    class Program
    {
        // async + Task lets Main await non-blocking I/O operations.
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting API automation task...");
            Console.WriteLine("---------------------------------\n");

            // "using var" disposes HttpClient automatically at the end of this scope.
            using var httpClient = new HttpClient();
            // Constructor injection: ApiClient depends on HttpClient.
            var apiClient = new ApiClient(httpClient);

            // const creates an immutable compile-time value.
            const string usersApiUrl = "https://jsonplaceholder.typicode.com/users";
            // await pauses this method until the HTTP task completes.
            string usersJson = await apiClient.GetAsync(usersApiUrl);

            // Generic type argument <List<UserDto>> tells the serializer target type.
            // "??" is the null-coalescing operator (fallback when deserialize returns null).
            var users = JsonSerializer.Deserialize<List<UserDto>>(usersJson, new JsonSerializerOptions
            {
                // Accept JSON names regardless of casing differences.
                PropertyNameCaseInsensitive = true
            }) ?? new List<UserDto>();

            // Service receives data and provides domain-focused query methods.
            var userService = new UserService(users);
            var sortedUsers = userService.GetUsersSortedByName().ToList();

            Console.WriteLine("User Directory:\n");

            // Compute dynamic column widths so output stays aligned even when data changes.
            int idWidth = Math.Max(2, sortedUsers.Max(u => u.Id.ToString().Length));
            int nameWidth = Math.Max(4, sortedUsers.Max(u => (u.Name ?? string.Empty).Length));
            int emailWidth = Math.Max(5, sortedUsers.Max(u => (u.Email ?? string.Empty).Length));
            int companyWidth = Math.Max(7, sortedUsers.Max(u => (u.Company?.Name ?? string.Empty).Length));

            string header = $"| {"ID".PadRight(idWidth)} | {"Name".PadRight(nameWidth)} | {"Email".PadRight(emailWidth)} | {"Company".PadRight(companyWidth)} |";
            string separator = $"+-{new string('-', idWidth)}-+-{new string('-', nameWidth)}-+-{new string('-', emailWidth)}-+-{new string('-', companyWidth)}-+";

            Console.WriteLine(separator);
            Console.WriteLine(header);
            Console.WriteLine(separator);

            // foreach iterates each element in the enumerable sequence.
            foreach (var user in sortedUsers)
            {
                // ?. is null-conditional access to avoid NullReferenceException.
                string companyName = user.Company?.Name ?? string.Empty;
                Console.WriteLine($"| {user.Id.ToString().PadRight(idWidth)} | {(user.Name ?? string.Empty).PadRight(nameWidth)} | {(user.Email ?? string.Empty).PadRight(emailWidth)} | {companyName.PadRight(companyWidth)} |");
            }

            Console.WriteLine(separator);

            Console.WriteLine("\nAutomation task completed.");
        }
    }
}