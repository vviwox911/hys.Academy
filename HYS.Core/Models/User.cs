using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HYS.Core.Models
{
    public class User
    {
        public const int MAX_NAME_LENGTH = 25;
        private User(int id, string name)
        {
            Id = id;
            Name = name;
            
        }

        public int Id { get;  }
        public string Name { get;  } = string.Empty;

        public static (User User, string Error) Create(int id, string name)
        {
            var error = string.Empty;

            if (string.IsNullOrEmpty(name) || name.Length > MAX_NAME_LENGTH)
                error = "Name is empty or too long";

            var user = new User(id, name);

            return (user, error);
        }
    }

}
