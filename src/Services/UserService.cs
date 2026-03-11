using System;
using System.Collections.Generic;
using System.Linq;
using ApiAutomationChallenge.Models;

namespace ApiAutomationChallenge.Services
{
    public class UserService
    {
        private readonly List<UserDto> _users;

        public UserService(List<UserDto> users)
        {
            _users = users;
        }

        public IEnumerable<UserDto> GetUsersByCompany(string companyName)
        {
            return _users.Where(user => user.Company.Name.Equals(companyName, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<UserDto> GetUsersSortedByName()
        {
            return _users.OrderBy(user => user.Name);
        }

        public UserDto GetUserById(int id)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }
    }
}