using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessTheNumber.ClassFolder
{
    public class Users
    {
        public string login { get; set; }
        public string password { get; set; }
    };
    public static class Auth
    {
        private static readonly List<Users> User = new List<Users>
        {
           new Users { login = "admin", password = "admin" },
           new Users { login = "player", password = "player" }
        };
        public static bool Check(string login, string password)
        {
            return User.Any(u => u.login == login && u.password == password);
        }
    }

}
