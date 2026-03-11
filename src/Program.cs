using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ApiAutomationChallenge.Models;
using ApiAutomationChallenge.Services;

namespace ApiAutomationChallenge
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting API automation task...");
            Console.WriteLine("---------------------------------\n");

            var userService = new UserService();
            await userService.FetchAndDisplayUsersAsync();

            Console.WriteLine("\nAutomation task completed.");
        }
    }
}