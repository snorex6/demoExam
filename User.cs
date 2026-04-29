using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demoB
{
    internal static class CurrentSession
    {
        public static User CurrentUser { get; set; }
    }

    internal class User
    {
        public UserRole Role { get; set; } = UserRole.Guest;
        public string SurName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }

        public enum UserRole
        {
            Guest,
            Client,
            Manager,
            Admin
        }
    }
}
