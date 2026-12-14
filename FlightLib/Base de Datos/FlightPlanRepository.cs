
using System;
using System.Collections.Generic;
using System.Data.SQLite;

//Aquesta classe només gestiona les operacions SQL (guarda i recupera de l'historial de la simulació)
//No crea ni modifica l'Stack: rep els estats que li passa FlightPlanHistory i els guarda a la base de dades

namespace FlightLib.Base_de_Datos
{
    public class FlightPlanRepository
    {
        private DataBase database;

        public FlightPlanRepository(DataBase database)
        {
            this.database = database;
        }

        // Crea la taula on es guardarà l'historial de la simulació
        public void CrearTabla()
        {
            string consulta = @"
                CREATE TABLE IF NOT EXISTS FlightPlanHistory
                (
                    UserEmail TEXT NOT NULL,
                    FlightId TEXT NOT NULL,
                    StepNumber INTEGER NOT NULL,
                    Speed REAL NOT NULL,
                    InitialSpeed REAL NOT NULL,
                    InitialX REAL NOT NULL,
                    InitialY REAL NOT NULL,
                    FinalX REAL NOT NULL,
                    FinalY REAL NOT NULL,
                    CurrentX REAL NOT NULL,
                    CurrentY REAL NOT NULL,
                    CompanyName TEXT NOT NULL DEFAULT '',
                    CompanyTelephone TEXT NOT NULL DEFAULT '',
                    CompanyEmail TEXT NOT NULL DEFAULT ''
                );";

            using (SQLiteCommand comando = new SQLiteCommand(consulta, database.Connection))
            {
                comando.ExecuteNonQuery();
            }

            AsegurarColumna("CompanyName"); // Añade el nombre de compañía a bases creadas por versiones anteriores.
            AsegurarColumna("CompanyTelephone"); // Añade el teléfono de compañía a bases creadas por versiones anteriores.
            AsegurarColumna("CompanyEmail"); // Añade el correo de compañía a bases creadas por versiones anteriores.

            string crearConfiguracion = @"
                CREATE TABLE IF NOT EXISTS FlightPlanSettings
                (
                    UserEmail TEXT NOT NULL PRIMARY KEY,
                    SecurityDistance REAL NOT NULL,
                    CycleTime REAL NOT NULL
                );"; // Define los parámetros de simulación asociados a una única cuenta.

            using (SQLiteCommand comando = new SQLiteCommand(crearConfiguracion, database.Connection)) // Prepara la creación de la tabla de configuración por usuario.
            {
                comando.ExecuteNonQuery(); // Crea la tabla de configuración si todavía no existe.
            }

            string crearCambios = @"
                CREATE TABLE IF NOT EXISTS FlightSpeedChanges
                (
                    UserEmail TEXT NOT NULL,
                    ChangeNumber INTEGER NOT NULL,
                    FlightId TEXT NOT NULL,
                    OldSpeed REAL NOT NULL,
                    NewSpeed REAL NOT NULL,
                    CompanyName TEXT NOT NULL DEFAULT '',
                    CompanyTelephone TEXT NOT NULL DEFAULT '',
                    CompanyEmail TEXT NOT NULL DEFAULT '',
                    PRIMARY KEY (UserEmail, ChangeNumber)
                );"; // Define el historial de cambios de velocidad separado por usuario.
            using (SQLiteCommand comando = new SQLiteCommand(crearCambios, database.Connection)) // Prepara la creación de la tabla de cambios.
            {
                comando.ExecuteNonQuery(); // Crea la tabla de cambios si todavía no existe.
            }
        }

        private void AsegurarColumna(string nombreColumna) // Migra una columna solo cuando falta en la tabla existente.
        {
            bool existe = false; // Registra si la columna ya está disponible en SQLite.
            using (SQLiteCommand comando = new SQLiteCommand("PRAGMA table_info(FlightPlanHistory);", database.Connection)) // Consulta las columnas actuales de la tabla de historial.
            using (SQLiteDataReader lector = comando.ExecuteReader()) // Abre el resultado de la consulta de metadatos.
            {
                while (lector.Read()) // Revisa las columnas devueltas por SQLite.
                {
                    if (string.Equals(Convert.ToString(lector["name"]), nombreColumna, StringComparison.OrdinalIgnoreCase)) // Compara el nombre sin distinguir mayúsculas.
                    {
                        existe = true; // Marca que no hace falta ejecutar una migración.
                        break; // Termina la búsqueda al encontrar la columna.
                    }
                }
            }

            if (!existe) // Migra solo bases de datos que todavía no tienen esta columna.
            {
                string consulta = "ALTER TABLE FlightPlanHistory ADD COLUMN " + nombreColumna + " TEXT NOT NULL DEFAULT '';"; // Añade la columna de texto con un valor compatible con filas antiguas.
                using (SQLiteCommand comando = new SQLiteCommand(consulta, database.Connection)) // Prepara la alteración de la tabla.
                {
                    comando.ExecuteNonQuery(); // Aplica la migración de la columna que falta.
                }
            }
        }

        // Guarda tot l'historial d'un usuari
        // Els estats han d'arribar ordenats del més antic al més recent
        public void GuardarHistorial(string email, List<List<FlightPlanData>> estados, double distanciaSeguridad, double tiempoCiclo, List<FlightSpeedChangeData> cambiosVelocidad)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("El correu de l'usuari no és vàlid.");
            }

            if (estados == null || estados.Count == 0)
            {
                throw new ArgumentException("No hi ha cap estat per guardar.");
            }

            using (SQLiteTransaction transaccion = database.Connection.BeginTransaction())
            {
                try
                {
                    // Eliminem l'historial anterior d'aquest usuari per evitar duplicats
                    string eliminar = @"
                        DELETE FROM FlightPlanHistory
                        WHERE UserEmail = @email;";

                    using (SQLiteCommand comandoEliminar = new SQLiteCommand(eliminar,database.Connection,transaccion))
                    {
                        comandoEliminar.Parameters.AddWithValue("@email", email);
                        comandoEliminar.ExecuteNonQuery();
                    }

                    string eliminarCambios = "DELETE FROM FlightSpeedChanges WHERE UserEmail = @email;"; // Sustituye el historial de cambios solo de esta cuenta.
                    using (SQLiteCommand comandoEliminarCambios = new SQLiteCommand(eliminarCambios, database.Connection, transaccion)) // Prepara la eliminación de cambios anteriores del usuario.
                    {
                        comandoEliminarCambios.Parameters.AddWithValue("@email", email); // Filtra la eliminación por el correo autenticado.
                        comandoEliminarCambios.ExecuteNonQuery(); // Borra únicamente los cambios guardados de esta cuenta.
                    }

                    // Inserim tots els estats de la simulació
                    string insertar = @"
                        INSERT INTO FlightPlanHistory
                        (
                            UserEmail,
                            FlightId,
                            StepNumber,
                            Speed,
                            InitialSpeed,
                            InitialX,
                            InitialY,
                            FinalX,
                            FinalY,
                            CurrentX,
                            CurrentY,
                            CompanyName,
                            CompanyTelephone,
                            CompanyEmail
                        )
                        VALUES
                        (
                            @email,
                            @flightId,
                            @stepNumber,
                            @speed,
                            @initialSpeed,
                            @initialX,
                            @initialY,
                            @finalX,
                            @finalY,
                            @currentX,
                            @currentY,
                            @companyName,
                            @companyTelephone,
                            @companyEmail
                        );";

                    for (int i = 0; i < estados.Count; i++)
                    {
                        List<FlightPlanData> estado = estados[i];

                        foreach (FlightPlanData dades in estado)
                        {
                            using (SQLiteCommand comandoInsertar =
                                new SQLiteCommand(
                                    insertar,
                                    database.Connection,
                                    transaccion))
                            {
                                comandoInsertar.Parameters.AddWithValue("@email", email);
                                comandoInsertar.Parameters.AddWithValue("@flightId", dades.FlightId);
                                comandoInsertar.Parameters.AddWithValue("@stepNumber", i);
                                comandoInsertar.Parameters.AddWithValue("@speed", dades.Speed);
                                comandoInsertar.Parameters.AddWithValue("@initialSpeed", dades.InitialSpeed);
                                comandoInsertar.Parameters.AddWithValue("@initialX", dades.InitialX);
                                comandoInsertar.Parameters.AddWithValue("@initialY", dades.InitialY);
                                comandoInsertar.Parameters.AddWithValue("@finalX", dades.FinalX);
                                comandoInsertar.Parameters.AddWithValue("@finalY", dades.FinalY);
                                comandoInsertar.Parameters.AddWithValue("@currentX", dades.CurrentX);
                                comandoInsertar.Parameters.AddWithValue("@currentY", dades.CurrentY);
                                comandoInsertar.Parameters.AddWithValue("@companyName", dades.CompanyName ?? string.Empty); // Guarda el nombre de compañía o una cadena vacía.
                                comandoInsertar.Parameters.AddWithValue("@companyTelephone", dades.CompanyTelephone ?? string.Empty); // Guarda el teléfono de compañía o una cadena vacía.
                                comandoInsertar.Parameters.AddWithValue("@companyEmail", dades.CompanyEmail ?? string.Empty); // Guarda el correo de compañía o una cadena vacía.
                                comandoInsertar.ExecuteNonQuery();
                            }
                        }
                    }

                    string guardarConfiguracion = @"
                        INSERT OR REPLACE INTO FlightPlanSettings
                        (UserEmail, SecurityDistance, CycleTime)
                        VALUES (@email, @securityDistance, @cycleTime);"; // Sustituye la configuración guardada únicamente para esta cuenta.
                    using (SQLiteCommand comandoConfiguracion = new SQLiteCommand(guardarConfiguracion, database.Connection, transaccion)) // Prepara el guardado de los parámetros de simulación.
                    {
                        comandoConfiguracion.Parameters.AddWithValue("@email", email); // Asocia la configuración al correo autenticado.
                        comandoConfiguracion.Parameters.AddWithValue("@securityDistance", distanciaSeguridad); // Guarda la distancia de seguridad actual.
                        comandoConfiguracion.Parameters.AddWithValue("@cycleTime", tiempoCiclo); // Guarda la duración actual del ciclo.
                        comandoConfiguracion.ExecuteNonQuery(); // Guarda los parámetros dentro de la misma transacción del historial.
                    }

                    string insertarCambio = @"
                        INSERT INTO FlightSpeedChanges
                        (UserEmail, ChangeNumber, FlightId, OldSpeed, NewSpeed, CompanyName, CompanyTelephone, CompanyEmail)
                        VALUES (@email, @changeNumber, @flightId, @oldSpeed, @newSpeed, @companyName, @companyTelephone, @companyEmail);"; // Guarda cada cambio de velocidad asociado a la cuenta.
                    if (cambiosVelocidad != null) // Permite guardar también simulaciones antiguas sin una colección de cambios.
                    {
                        for (int i = 0; i < cambiosVelocidad.Count; i++) // Conserva el orden cronológico de los cambios.
                        {
                            FlightSpeedChangeData cambio = cambiosVelocidad[i]; // Recupera el cambio que se guardará.
                            using (SQLiteCommand comandoCambio = new SQLiteCommand(insertarCambio, database.Connection, transaccion)) // Prepara la inserción del cambio dentro de la transacción.
                            {
                                comandoCambio.Parameters.AddWithValue("@email", email); // Asocia el registro al correo autenticado.
                                comandoCambio.Parameters.AddWithValue("@changeNumber", i); // Guarda la posición del cambio en la secuencia.
                                comandoCambio.Parameters.AddWithValue("@flightId", cambio.FlightId ?? string.Empty); // Guarda el ID del avión o una cadena vacía.
                                comandoCambio.Parameters.AddWithValue("@oldSpeed", cambio.OldSpeed); // Guarda la velocidad anterior.
                                comandoCambio.Parameters.AddWithValue("@newSpeed", cambio.NewSpeed); // Guarda la velocidad nueva.
                                comandoCambio.Parameters.AddWithValue("@companyName", cambio.CompanyName ?? string.Empty); // Guarda el nombre de compañía o una cadena vacía.
                                comandoCambio.Parameters.AddWithValue("@companyTelephone", cambio.CompanyTelephone ?? string.Empty); // Guarda el teléfono o una cadena vacía.
                                comandoCambio.Parameters.AddWithValue("@companyEmail", cambio.CompanyEmail ?? string.Empty); // Guarda el correo de compañía o una cadena vacía.
                                comandoCambio.ExecuteNonQuery(); // Inserta este cambio dentro de la transacción de la simulación.
                            }
                        }
                    }

                    transaccion.Commit();
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        public bool CargarConfiguracion(string email, out double distanciaSeguridad, out double tiempoCiclo) // Recupera parámetros solo de la cuenta autenticada.
        {
            if (string.IsNullOrWhiteSpace(email)) // Valida que la búsqueda tenga un propietario.
            {
                throw new ArgumentException("El correu de l'usuari no és vàlid."); // Impide consultas sin identidad de usuario.
            }

            distanciaSeguridad = 20; // Proporciona el valor predeterminado si no hay configuración guardada.
            tiempoCiclo = 5; // Proporciona el valor predeterminado si no hay configuración guardada.
            string consulta = "SELECT SecurityDistance, CycleTime FROM FlightPlanSettings WHERE UserEmail = @email LIMIT 1;"; // Filtra la lectura por el correo del usuario.
            using (SQLiteCommand comando = new SQLiteCommand(consulta, database.Connection)) // Prepara la consulta parametrizada de configuración.
            {
                comando.Parameters.AddWithValue("@email", email); // Vincula el correo recibido desde el login.
                using (SQLiteDataReader lector = comando.ExecuteReader()) // Ejecuta la consulta con el filtro propietario.
                {
                    if (lector.Read()) // Comprueba si existe una configuración guardada.
                    {
                        distanciaSeguridad = Convert.ToDouble(lector["SecurityDistance"]); // Restaura la distancia de seguridad persistida.
                        tiempoCiclo = Convert.ToDouble(lector["CycleTime"]); // Restaura el tiempo de ciclo persistido.
                        return true; // Indica que se recuperaron los parámetros guardados.
                    }
                }
            }

            return false; // Indica que la cuenta todavía no tiene parámetros guardados.
        }

        public List<FlightSpeedChangeData> CargarCambiosVelocidad(string email) // Recupera los cambios de velocidad del usuario indicado.
        {
            if (string.IsNullOrWhiteSpace(email)) // Valida que la consulta tenga un usuario propietario.
            {
                throw new ArgumentException("El correu de l'usuari no és vàlid."); // Impide recuperar registros sin identidad autenticada.
            }

            List<FlightSpeedChangeData> cambios = new List<FlightSpeedChangeData>(); // Prepara la lista que recibirá los cambios persistidos.
            string consulta = @"
                SELECT FlightId, OldSpeed, NewSpeed, CompanyName, CompanyTelephone, CompanyEmail
                FROM FlightSpeedChanges
                WHERE UserEmail = @email
                ORDER BY ChangeNumber ASC;"; // Limita la lectura al propietario y mantiene el orden de los cambios.
            using (SQLiteCommand comando = new SQLiteCommand(consulta, database.Connection)) // Prepara la consulta parametrizada del historial de cambios.
            {
                comando.Parameters.AddWithValue("@email", email); // Vincula el correo del usuario autenticado.
                using (SQLiteDataReader lector = comando.ExecuteReader()) // Ejecuta la consulta del historial.
                {
                    while (lector.Read()) // Recorre los cambios guardados en orden.
                    {
                        FlightSpeedChangeData cambio = new FlightSpeedChangeData // Construye un cambio desde una fila de SQLite.
                        {
                            FlightId = Convert.ToString(lector["FlightId"]), // Recupera el ID del avión.
                            OldSpeed = Convert.ToDouble(lector["OldSpeed"]), // Recupera la velocidad anterior.
                            NewSpeed = Convert.ToDouble(lector["NewSpeed"]), // Recupera la velocidad nueva.
                            CompanyName = Convert.ToString(lector["CompanyName"]), // Recupera el nombre de compañía.
                            CompanyTelephone = Convert.ToString(lector["CompanyTelephone"]), // Recupera el teléfono de compañía.
                            CompanyEmail = Convert.ToString(lector["CompanyEmail"]) // Recupera el correo de compañía.
                        };
                        cambios.Add(cambio); // Añade el registro recuperado al historial en memoria.
                    }
                }
            }

            return cambios; // Devuelve el historial del usuario autenticado.
        }

        // Recupera tots els estats d'un usuari en ordre cronològic per reconstruir la simulació
        public List<List<FlightPlanData>> CargarHistorial(string email)
        {
            List<List<FlightPlanData>> estados =
                new List<List<FlightPlanData>>();

            string consulta = @"
                SELECT
                    FlightId,
                    StepNumber,
                    Speed,
                    InitialSpeed,
                    InitialX,
                    InitialY,
                    FinalX,
                    FinalY,
                    CurrentX,
                    CurrentY,
                    CompanyName,
                    CompanyTelephone,
                    CompanyEmail
                FROM FlightPlanHistory
                WHERE UserEmail = @email
                ORDER BY StepNumber ASC, FlightId ASC;";

            using (SQLiteCommand comando = new SQLiteCommand(consulta, database.Connection))
            {
                comando.Parameters.AddWithValue("@email", email);

                using (SQLiteDataReader lector = comando.ExecuteReader())
                {
                    int pasoActual = -1;
                    List<FlightPlanData> estadoActual = null;

                    while (lector.Read())
                    {
                        int numeroPaso = Convert.ToInt32(lector["StepNumber"]);

                        // Quan canviem de pas, comencem un estat nou
                        if (numeroPaso != pasoActual)
                        {
                            estadoActual = new List<FlightPlanData>();
                            estados.Add(estadoActual);
                            pasoActual = numeroPaso;
                        }

                        FlightPlanData dades = new FlightPlanData();

                        dades.FlightId = Convert.ToString(lector["FlightId"]);
                        dades.Speed = Convert.ToDouble(lector["Speed"]);
                        dades.InitialSpeed = Convert.ToDouble(lector["InitialSpeed"]);
                        dades.InitialX = Convert.ToDouble(lector["InitialX"]);
                        dades.InitialY = Convert.ToDouble(lector["InitialY"]);
                        dades.FinalX = Convert.ToDouble(lector["FinalX"]);
                        dades.FinalY = Convert.ToDouble(lector["FinalY"]);
                        dades.CurrentX = Convert.ToDouble(lector["CurrentX"]);
                        dades.CurrentY = Convert.ToDouble(lector["CurrentY"]);
                        dades.CompanyName = Convert.ToString(lector["CompanyName"]); // Recupera el nombre de compañía guardado.
                        dades.CompanyTelephone = Convert.ToString(lector["CompanyTelephone"]); // Recupera el teléfono de compañía guardado.
                        dades.CompanyEmail = Convert.ToString(lector["CompanyEmail"]); // Recupera el correo de compañía guardado.

                        estadoActual.Add(dades);
                    }
                }
            }

            return estados;
        }
    }
}
