using Microsoft.AspNetCore.Http;
using System.Text.Json;
using NorionAdvisor.Models;
using Microsoft.AspNetCore.Mvc;

namespace NorionAdvisor.Helpers
{
    public class SessionHelper
    {
        public static IActionResult ValidateUserSession(HttpContext httpContext, out UserModel userData)
        {
            // Initialize userData
            userData = null;

            // Retrieve user data from session
            string userDataJson = httpContext.Session.GetString("UserData");

            if (!string.IsNullOrEmpty(userDataJson))
            {
                // Deserialize JSON into an object
                userData = JsonSerializer.Deserialize<UserModel>(userDataJson);

                // Print user data for debugging
                //Console.WriteLine("User Data from Session:");
                //Console.WriteLine(userDataJson);

                return null; // No need for redirection, user is logged in
            }
            else
            {
                // Redirect to the Login page if session data is not present
                return new RedirectToPageResult("/Login");
            }
        }
    }
}
