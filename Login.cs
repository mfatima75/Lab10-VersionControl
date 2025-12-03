using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeShopApp
{
   
        public class Login
        {
            private string correctUsername = "admin";
            private string correctPassword = "1234";

            public bool Authenticate(string username, string password)
            {
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                    return false;

                return username == correctUsername && password == correctPassword;
            }
        }
    }


