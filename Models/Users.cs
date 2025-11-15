using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Users
    {

            public Users(string name, string username, string password, string direccions)
            {
                this.Name = name;
                this.Username = username;
                this.Password = password;
                this.Direccion = new List<Direccion>();
            }

        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<Direccion> Direccion { get; set; } = new List<Direccion>();


            public override string ToString()
            {
                return $"{this.Name},{this.Username},{this.Password},[]{Environment.NewLine}";
            }
    }
}
