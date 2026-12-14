using System;

namespace FlightLib.Base_de_Datos
{
    public class FlightPlanData
    {
        public string UserEmail { get; set; }
        public string FlightId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }

        public double Speed { get; set; }
        public double InitialSpeed { get; set; }

        public double InitialX { get; set; }
        public double InitialY { get; set; }

        public double FinalX { get; set; }
        public double FinalY { get; set; }

        public double CurrentX { get; set; }
        public double CurrentY { get; set; }
    }

    public class FlightSpeedChangeData
    {
        public string FlightId { get; set; }
        public double OldSpeed { get; set; }
        public double NewSpeed { get; set; }
        public string CompanyName { get; set; }
        public string CompanyTelephone { get; set; }
        public string CompanyEmail { get; set; }

        public string ToDisplayString()
        {
            return string.Format(
                "ID del avión: {0}\r\n" +
                "Velocidad anterior: {1:F2}\r\n" +
                "Velocidad nueva: {2:F2}\r\n" +
                "Compañía: {3}\r\n" +
                "Teléfono: {4}\r\n" +
                "Email: {5}",
                FlightId ?? string.Empty,
                OldSpeed,
                NewSpeed,
                string.IsNullOrWhiteSpace(CompanyName) ? "No especificada" : CompanyName,
                string.IsNullOrWhiteSpace(CompanyTelephone) ? "No disponible" : CompanyTelephone,
                string.IsNullOrWhiteSpace(CompanyEmail) ? "No disponible" : CompanyEmail);
        }
    }
}
