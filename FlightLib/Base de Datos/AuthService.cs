using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Esta clase se encarga del login

namespace FlightLib.Base_de_Datos
{
    public class AuthService
    {
        private UserRepository repository;

        public AuthService(DataBase database)
        {
            this.repository = new UserRepository(database);
        }
        public bool EmailExists(string email)
        {
            User user = repository.GetByEmail(email);

            if (user == null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
