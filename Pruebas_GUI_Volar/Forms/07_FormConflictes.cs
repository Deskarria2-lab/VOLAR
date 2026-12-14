using FlightLib;
using FlightLib.Base_de_Datos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Pruebas_GUI_Volar
{
    public partial class finestraConflictes : Form
    {
        private FlightPlanList llistaVols;
        private double distanciaSeguretat;
        private readonly List<FlightSpeedChangeData> cambiosVelocidad;

        public finestraConflictes(FlightPlanList lista, double dSeg, string avions, List<FlightSpeedChangeData> cambiosVelocidad)
        {
            InitializeComponent();
            llistaVols = lista;
            distanciaSeguretat = dSeg;
            this.cambiosVelocidad = cambiosVelocidad ?? new List<FlightSpeedChangeData>();
            LabelConflicte.Text = "Hi ha conflicte entre els avions: " + avions + ". Vols solucionar-lo?";
        }

        private void solucionarConflicte_Click(object sender, EventArgs e)
        {
            ConflictDetector detector = new ConflictDetector(llistaVols, distanciaSeguretat);
            Dictionary<FlightPlan, double> velocitatsAnteriors = new Dictionary<FlightPlan, double>();

            for (int i = 0; i < llistaVols.GetNPlanes(); i++)
            {
                FlightPlan avio = llistaVols.GetFlightPlan(i);
                if (avio != null)
                {
                    velocitatsAnteriors[avio] = avio.GetVelocidad();
                }
            }

            foreach (FlightPlan vuelo in detector.ConflictosDetectados())
            {
                vuelo.Restart();
            }

            List<FlightPlan> avionesCambiados = detector.ResolverConflictos();
            StringBuilder mensaje = new StringBuilder();
            if (avionesCambiados.Count == 0)
            {
                mensaje.Append("No se aplicaron cambios de velocidad a ningún avión.");
            }
            else
            {
                mensaje.AppendLine("Cambios de velocidad aplicados:");
                mensaje.AppendLine();
                for (int i = 0; i < avionesCambiados.Count; i++)
                {
                    FlightPlan avion = avionesCambiados[i];
                    double velocidadAnterior;
                    if (!velocitatsAnteriors.TryGetValue(avion, out velocidadAnterior))
                    {
                        velocidadAnterior = avion.GetVelocidad();
                    }

                    string companyia = string.IsNullOrWhiteSpace(avion.GetCompanyName()) ? "No especificada" : avion.GetCompanyName();
                    string telefon = string.IsNullOrWhiteSpace(avion.GetCompanyTelephone()) ? "No disponible" : avion.GetCompanyTelephone();
                    string correu = string.IsNullOrWhiteSpace(avion.GetCompanyEmail()) ? "No disponible" : avion.GetCompanyEmail();
                    mensaje.AppendLine(string.Format("ID del avión: {0}", avion.Getid()));
                    mensaje.AppendLine(string.Format("Velocidad anterior: {0:F2}", velocidadAnterior));
                    mensaje.AppendLine(string.Format("Velocidad nueva: {0:F2}", avion.GetVelocidad()));
                    mensaje.AppendLine(string.Format("Compañía: {0}", companyia));
                    mensaje.AppendLine(string.Format("Teléfono: {0}", telefon));
                    mensaje.AppendLine(string.Format("Email: {0}", correu));

                    FlightSpeedChangeData cambio = new FlightSpeedChangeData
                    {
                        FlightId = avion.Getid(),
                        OldSpeed = velocidadAnterior,
                        NewSpeed = avion.GetVelocidad(),
                        CompanyName = avion.GetCompanyName(),
                        CompanyTelephone = avion.GetCompanyTelephone(),
                        CompanyEmail = avion.GetCompanyEmail()
                    };
                    cambiosVelocidad.Add(cambio);

                    if (i < avionesCambiados.Count - 1)
                    {
                        mensaje.AppendLine();
                    }
                }
            }

            MessageBox.Show(mensaje.ToString(), "Resultado de la resolución", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void noSolucionarConflicte_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
