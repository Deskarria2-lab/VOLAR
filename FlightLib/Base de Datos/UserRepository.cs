
using System;
using System.Data;
using System.Data.SQLite;

namespace FlightLib.Base_de_Datos
{
    public class UserRepository
    {
        public DataBase database;

        public UserRepository(DataBase database)
        {
            if (database == null) // Rechaza repositorios sin una conexión de base de datos válida.
            {
                throw new ArgumentNullException("database"); // Informa al llamador de que falta la base de datos.
            }

            this.database = database;
        }

        // Afegir un usuari
        public void AddUsers(User user)
        {
            if (user == null) // Impide guardar una referencia de usuario nula.
            {
                throw new ArgumentNullException("user"); // Informa al llamador de que falta el usuario.
            }

            const string query = "INSERT INTO users (email, username, hash, salt, password) VALUES (@email, @username, @hash, @salt, @password);"; // Define la inserción usando parámetros.
            using (SQLiteCommand command = new SQLiteCommand(query, database.Connection)) // Crea y libera el comando de inserción.
            {
                command.Parameters.AddWithValue("@email", user.Email ?? string.Empty); // Añade el correo como dato, no como SQL.
                command.Parameters.AddWithValue("@username", user.Username ?? string.Empty); // Añade el nombre de usuario como dato.
                command.Parameters.AddWithValue("@hash", user.Hash ?? string.Empty); // Añade el hash o una cadena vacía.
                command.Parameters.AddWithValue("@salt", user.Salt ?? string.Empty); // Añade la sal o una cadena vacía.
                command.Parameters.AddWithValue("@password", user.Password ?? string.Empty); // Añade la contraseña como dato.
                command.ExecuteNonQuery(); // Guarda la cuenta en SQLite.
            }
        }

        // Obtenir tots els usuaris
        public DataTable GetUsers()
        {
            DataTable dt = new DataTable();

            string sql = "SELECT * FROM users";

            SQLiteDataAdapter adp =
                new SQLiteDataAdapter(sql, database.Connection);

            adp.Fill(dt);

            return dt;
        }

        // Buscar un usuari pel seu email
        public User GetByEmail(string email)
        {
            return FindUser("email = @login", email); // Busca solo por correo para conservar el comportamiento existente.
        }

        public User GetByLogin(string login)
        {
            return FindUser("email = @login OR username = @login", login); // Permite iniciar sesión con correo o nombre de usuario.
        }

        private User FindUser(string filter, string login)
        {
            if (string.IsNullOrWhiteSpace(login)) // Evita consultar SQLite con un identificador vacío.
            {
                return null; // Indica que no existe un usuario para una entrada vacía.
            }

            string query = "SELECT email, username, hash, salt, password FROM users WHERE " + filter + " LIMIT 1;"; // Combina solo filtros internos y fijos con la consulta.
            using (SQLiteCommand command = new SQLiteCommand(query, database.Connection)) // Crea el comando de consulta y libera sus recursos.
            {
                command.Parameters.AddWithValue("@login", login); // Pasa el identificador como parámetro SQLite.
                using (SQLiteDataReader reader = command.ExecuteReader()) // Ejecuta la consulta y gestiona el lector.
                {
                    if (!reader.Read()) // Comprueba si la consulta no encontró una cuenta.
                    {
                        return null; // Indica que no hay una cuenta coincidente.
                    }

                    return new User // Convierte la fila encontrada al modelo de usuario.
                    {
                        Email = reader["email"].ToString(), // Copia el correo guardado.
                        Username = reader["username"].ToString(), // Copia el nombre de usuario guardado.
                        Hash = reader["hash"].ToString(), // Copia el hash guardado.
                        Salt = reader["salt"].ToString(), // Copia la sal guardada.
                        Password = reader["password"].ToString() // Copia la contraseña guardada.
                    };
                }
            }
        }

        public void DeleteByEmail(string email)
        {
            // DELETE (SQLite)
            string query = "DELETE FROM users WHERE email = '" + email + "'";

            SQLiteCommand command = new SQLiteCommand(query, database.Connection);

            int rows = command.ExecuteNonQuery();
        }
    }
}
