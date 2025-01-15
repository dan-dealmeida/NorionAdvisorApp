using Microsoft.AspNetCore.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NorionAdvisor.Models;

namespace NorionAdvisor.Helpers
{
    public static class SessionHelper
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
                return null; // User session is valid
            }
            else
            {
                // Redirect to Login if session data is missing
                return new RedirectToPageResult("/Login");
            }
        }

        public static T? GetSessionData<T>(HttpContext httpContext, string key) where T : class
        {
            var jsonData = httpContext.Session.GetString(key);
            return string.IsNullOrEmpty(jsonData) ? null : JsonSerializer.Deserialize<T>(jsonData);
        }
    }
}
