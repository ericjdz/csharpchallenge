using System;
using System.Collections.Generic;
using System.Linq;
using ApiAutomationChallenge.Models;

namespace ApiAutomationChallenge.Services
{
    // Service layer centralizes business/query logic over user data.
    public class UserService
    {
        // List<T> is a mutable generic collection with strong typing.
        private readonly List<UserDto> _users;

        // Constructor receives data source for this service instance.
        public UserService(List<UserDto> users)
        {
            _users = users;
        }

        // Returns IEnumerable<T> so callers can enumerate results without caring about concrete collection type.
        public IEnumerable<UserDto> GetUsersByCompany(string companyName)
        {
            // LINQ Where filters sequence using a lambda expression.
            // OrdinalIgnoreCase compares text case-insensitively and culture-independently.
            return _users.Where(user => user.Company.Name.Equals(companyName, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<UserDto> GetUsersSortedByName()
        {
            // LINQ OrderBy sorts ascending by the selected key.
            return _users.OrderBy(user => user.Name);
        }

        public UserDto GetUserById(int id)
        {
            // FirstOrDefault returns first match or null/default when not found.
            return _users.FirstOrDefault(user => user.Id == id);
        }
    }
}