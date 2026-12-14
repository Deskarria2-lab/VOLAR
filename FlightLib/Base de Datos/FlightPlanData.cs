using System; // Importa los métodos para validar cadenas y formatear el resumen.

// FlightPlanData emmagatzema una còpia de les dades d'un avió en un instant concret.
// Permet conservar les posicions i velocitats de cada avió al llarg de la simulació.
namespace FlightLib.Base_de_Datos
{
    public class FlightPlanData
    {
        public string UserEmail { get; set; }
        public string FlightId { get; set; }
        public string CompanyName { get; set; } // Conserva el nombre de la compañía editable del vuelo.
        public string CompanyTelephone { get; set; } // Conserva el teléfono de contacto editable del vuelo.
        public string CompanyEmail { get; set; } // Conserva el correo de contacto editable del vuelo.

        public double Speed { get; set; }
        public double InitialSpeed { get; set; }

        public double InitialX { get; set; }
        public double InitialY { get; set; }

        public double FinalX { get; set; }
        public double FinalY { get; set; }

        public double CurrentX { get; set; }
        public double CurrentY { get; set; }
    }

    public class FlightSpeedChangeData // Representa un cambio de velocidad registrado en la simulación.
    {
        public string FlightId { get; set; } // Conserva el identificador del avión modificado.
        public double OldSpeed { get; set; } // Conserva la velocidad que tenía antes del cambio.
        public double NewSpeed { get; set; } // Conserva la velocidad asignada después del cambio.
        public string CompanyName { get; set; } // Conserva el nombre de la compañía del avión.
        public string CompanyTelephone { get; set; } // Conserva el teléfono de la compañía del avión.
        public string CompanyEmail { get; set; } // Conserva el correo de la compañía del avión.

        public string ToDisplayString() // Construye el detalle para los popups individuales y el resumen.
        {
            return string.Format( // Formatea todos los datos del cambio en una sola entrada legible.
                "ID del avión: {0}\r\n" + // Incluye el identificador del avión modificado.
                "Velocidad anterior: {1:F2}\r\n" + // Incluye la velocidad antes del cambio.
                "Velocidad nueva: {2:F2}\r\n" + // Incluye la velocidad después del cambio.
                "Compañía: {3}\r\n" + // Incluye el nombre de la compañía o un texto alternativo.
                "Teléfono: {4}\r\n" + // Incluye el teléfono o un texto alternativo.
                "Email: {5}", // Incluye el correo o un texto alternativo.
                FlightId ?? string.Empty, // Sustituye por vacío un identificador nulo.
                OldSpeed, // Proporciona la velocidad anterior al formato.
                NewSpeed, // Proporciona la velocidad nueva al formato.
                string.IsNullOrWhiteSpace(CompanyName) ? "No especificada" : CompanyName, // Muestra un valor legible si no hay compañía.
                string.IsNullOrWhiteSpace(CompanyTelephone) ? "No disponible" : CompanyTelephone, // Muestra un valor legible si no hay teléfono.
                string.IsNullOrWhiteSpace(CompanyEmail) ? "No disponible" : CompanyEmail); // Muestra un valor legible si no hay correo.
        }
    }
}
