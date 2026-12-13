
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
            this.database = database;
        }

        // Afegir un usuari
        public void AddUsers(User user)
        {
            string query = "INSERT INTO users VALUES ('"
                + user.Email + "', '"
                + user.Username + "', '"
                + user.Hash + "', '"
                + user.Salt + "', '"
                + user.Password + "')";

            SQLiteCommand command =
                new SQLiteCommand(query, database.Connection);

            command.ExecuteNonQuery();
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
            string sql = "SELECT * FROM users WHERE email = '"
                + email + "'";

            DataTable dt = new DataTable();

            SQLiteDataAdapter adp =
                new SQLiteDataAdapter(sql, database.Connection);

            adp.Fill(dt);

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            User user = new User();

            user.Email = dt.Rows[0]["email"].ToString();
            user.Username = dt.Rows[0]["username"].ToString();
            user.Password = dt.Rows[0]["password"].ToString();
            user.Hash = dt.Rows[0]["hash"].ToString();
            user.Salt = dt.Rows[0]["salt"].ToString();

            return user;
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
