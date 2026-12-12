using System;
using System.Collections.Generic;
using System.Data.SQLite;
using FlightLib;

namespace FlightLib.Base_de_Datos
{
    public class FlightCompanyRepository
    {
        private void CreateTableInternal(DataBase database)
        {
            string query = @"
                CREATE TABLE IF NOT EXISTS FlightCompanies
                (
                    Name TEXT PRIMARY KEY,
                    Telephone TEXT NOT NULL,
                    Email TEXT NOT NULL
                );";

            using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
            {
                command.ExecuteNonQuery(); // Crea la taula si encara no existeix.
            }
        }

        public void CreateTable()
        {
            DataBase database = new DataBase(); // Prepara l'accés a la base de dades.
            database.Iniciar(); // Obre la connexió.

            try
            {
                CreateTableInternal(database); // Assegura que la taula d'empreses existeix.
            }
            finally
            {
                database.Cerrar(); // Tanca la connexió encara que hi hagi un error.
            }
        }

        public List<FlightCompanies> GetAllCompanies()
        {
            List<FlightCompanies> companies = new List<FlightCompanies>(); // Prepara la llista que retornarem.
            DataBase database = new DataBase(); // Prepara l'accés a la base de dades.
            database.Iniciar(); // Obre la connexió.

            try
            {
                CreateTableInternal(database); // Assegura que la taula existeix abans de consultar-la.
                string query = "SELECT Name, Telephone, Email FROM FlightCompanies ORDER BY Name;";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read()) // Llegeix cada empresa retornada per la consulta.
                    {
                        FlightCompanies company = new FlightCompanies(); // Crea l'objecte d'una empresa.
                        company.Name = Convert.ToString(reader["Name"]); // Copia el nom llegit de la base de dades.
                        company.Telephone = Convert.ToString(reader["Telephone"]); // Copia el telèfon llegit.
                        company.Email = Convert.ToString(reader["Email"]); // Copia el correu llegit.
                        companies.Add(company); // Afegeix l'empresa a la llista.
                    }
                }

                return companies; // Retorna totes les empreses trobades.
            }
            finally
            {
                database.Cerrar(); // Tanca la connexió després de llegir les dades.
            }
        }

        public FlightCompanies GetCompanyByName(string name)
        {
            FlightCompanies company = null; // Comença sense cap empresa trobada.
            DataBase database = new DataBase(); // Prepara l'accés a la base de dades.
            database.Iniciar(); // Obre la connexió.

            try
            {
                CreateTableInternal(database); // Assegura que la taula existeix abans de cercar-hi.
                string query = "SELECT Name, Telephone, Email FROM FlightCompanies WHERE Name = @name;";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                {
                    command.Parameters.AddWithValue("@name", name); // Passa el nom com a paràmetre SQL.

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // Continua només si la consulta ha trobat l'empresa.
                        {
                            company = new FlightCompanies(); // Crea l'objecte amb les dades trobades.
                            company.Name = Convert.ToString(reader["Name"]); // Desa el nom.
                            company.Telephone = Convert.ToString(reader["Telephone"]); // Desa el telèfon.
                            company.Email = Convert.ToString(reader["Email"]); // Desa el correu.
                        }
                    }
                }

                return company; // Retorna l'empresa o null si no s'ha trobat.
            }
            finally
            {
                database.Cerrar(); // Tanca la connexió després de cercar.
            }
        }

        public void AddCompany(FlightCompanies company)
        {
            if (company == null) throw new ArgumentNullException("company"); // Rebutja una empresa inexistent.
            if (string.IsNullOrWhiteSpace(company.Name)) throw new ArgumentException("Cal indicar el nom.");
            if (string.IsNullOrWhiteSpace(company.Telephone)) throw new ArgumentException("Cal indicar el telèfon.");
            if (string.IsNullOrWhiteSpace(company.Email)) throw new ArgumentException("Cal indicar el correu.");

            DataBase database = new DataBase(); // Prepara l'accés a la base de dades.
            database.Iniciar(); // Obre la connexió.

            try
            {
                CreateTableInternal(database); // Assegura que la taula existeix abans d'afegir-hi dades.
                string query = @"
                    INSERT INTO FlightCompanies (Name, Telephone, Email)
                    VALUES (@name, @telephone, @email);";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                {
                    command.Parameters.AddWithValue("@name", company.Name); // Passa el nom de forma segura.
                    command.Parameters.AddWithValue("@telephone", company.Telephone); // Passa el telèfon.
                    command.Parameters.AddWithValue("@email", company.Email); // Passa el correu.
                    command.ExecuteNonQuery(); // Desa l'empresa.
                }
            }
            finally
            {
                database.Cerrar(); // Tanca la connexió després de desar.
            }
        }

        public void AddOrUpdateCompany(FlightCompanies company)
        {
            if (company == null) throw new ArgumentNullException("company");
            if (string.IsNullOrWhiteSpace(company.Name)) throw new ArgumentException("Cal indicar el nom.");
            if (string.IsNullOrWhiteSpace(company.Telephone)) throw new ArgumentException("Cal indicar el telèfon.");
            if (string.IsNullOrWhiteSpace(company.Email)) throw new ArgumentException("Cal indicar el correu.");

            DataBase database = new DataBase();
            database.Iniciar();

            try
            {
                CreateTableInternal(database);
                string query = @"
                    INSERT OR REPLACE INTO FlightCompanies (Name, Telephone, Email)
                    VALUES (@name, @telephone, @email);";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                {
                    command.Parameters.AddWithValue("@name", company.Name.Trim());
                    command.Parameters.AddWithValue("@telephone", company.Telephone.Trim());
                    command.Parameters.AddWithValue("@email", company.Email.Trim());
                    command.ExecuteNonQuery();
                }
            }
            finally
            {
                database.Cerrar();
            }
        }

        public bool DeleteCompany(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Cal indicar el nom.");

            int rowsAffected = 0; // Guarda quantes files s'han eliminat.
            DataBase database = new DataBase(); // Prepara l'accés a la base de dades.
            database.Iniciar(); // Obre la connexió.

            try
            {
                CreateTableInternal(database); // Assegura que la taula existeix abans d'eliminar-hi dades.
                string query = "DELETE FROM FlightCompanies WHERE Name = @name;";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                {
                    command.Parameters.AddWithValue("@name", name); // Indica quina empresa s'ha d'eliminar.
                    rowsAffected = command.ExecuteNonQuery(); // Executa l'eliminació.
                }

                return rowsAffected > 0; // Retorna true només si s'ha eliminat una empresa.
            }
            finally
            {
                database.Cerrar(); // Tanca la connexió després d'eliminar.
            }
        }
    }
}