using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ReqnrollProject1.Maps
{
    public static class LoginMap
    {
        private static Dictionary<string, object> login;
        public static string token;

        public static Dictionary<string, object> GetLogin()
        {
            return login;
        }

        public static void InitLogin()
        {
            login = new Dictionary<string, object>
            {
                { "email", "aluno@email.com" },
                { "senha", "123456" }
            };
        }
    }
}