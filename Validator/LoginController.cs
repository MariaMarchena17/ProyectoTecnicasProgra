using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using FileHandler;


namespace LoginController
{
    public class ValidateCredentials
    {

        IDataHandler<Users> manejadorJson;
        List<Users> usuarios;
        List<Users> _usuarios;


        public ValidateCredentials(List<Users> usuarios)
        {
            string archivoJson = "users.json";
            manejadorJson = new JsonHandler<Users>();
            usuarios = manejadorJson.LoadData(archivoJson);

            _usuarios = usuarios ?? new List<Users>();
        }

        public bool Validate(string username, string password)
        {
            // Compara las credenciales con los usuarios cargados desde el JSON
            foreach (var u in _usuarios)
            {
                if (u.Username == username && u.Password == password)
                    return true;
            }
            return false;
        }
    }

}
