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
                command.ExecuteNonQuery();
            }
        }

        public void CreateTable()
        {
            DataBase database = new DataBase();
            database.Iniciar();

            try
            {
                CreateTableInternal(database);
            }
            finally
            {
                database.Cerrar();
            }
        }

        public List<FlightCompanies> GetAllCompanies()
        {
            List<FlightCompanies> companies = new List<FlightCompanies>();
            DataBase database = new DataBase();
            database.Iniciar();

            try
            {
                CreateTableInternal(database);
                string query = "SELECT Name, Telephone, Email FROM FlightCompanies ORDER BY Name;";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        FlightCompanies company = new FlightCompanies();
                        company.Name = Convert.ToString(reader["Name"]);
                        company.Telephone = Convert.ToString(reader["Telephone"]);
                        company.Email = Convert.ToString(reader["Email"]);
                        companies.Add(company);
                    }
                }

                return companies;
            }
            finally
            {
                database.Cerrar();
            }
        }

        public FlightCompanies GetCompanyByName(string name)
        {
            FlightCompanies company = null;
            DataBase database = new DataBase();
            database.Iniciar();

            try
            {
                CreateTableInternal(database);
                string query = "SELECT Name, Telephone, Email FROM FlightCompanies WHERE Name = @name;";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                {
                    command.Parameters.AddWithValue("@name", name);

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            company = new FlightCompanies();
                            company.Name = Convert.ToString(reader["Name"]);
                            company.Telephone = Convert.ToString(reader["Telephone"]);
                            company.Email = Convert.ToString(reader["Email"]);
                        }
                    }
                }

                return company;
            }
            finally
            {
                database.Cerrar();
            }
        }

        public void AddCompany(FlightCompanies company)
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
                    INSERT INTO FlightCompanies (Name, Telephone, Email)
                    VALUES (@name, @telephone, @email);";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                {
                    command.Parameters.AddWithValue("@name", company.Name);
                    command.Parameters.AddWithValue("@telephone", company.Telephone);
                    command.Parameters.AddWithValue("@email", company.Email);
                    command.ExecuteNonQuery();
                }
            }
            finally
            {
                database.Cerrar();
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

            int rowsAffected = 0;
            DataBase database = new DataBase();
            database.Iniciar();

            try
            {
                CreateTableInternal(database);
                string query = "DELETE FROM FlightCompanies WHERE Name = @name;";

                using (SQLiteCommand command = new SQLiteCommand(query, database.Connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    rowsAffected = command.ExecuteNonQuery();
                }

                return rowsAffected > 0;
            }
            finally
            {
                database.Cerrar();
            }
        }
    }
}