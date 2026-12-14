using FlightLib;
using FlightLib.Base_de_Datos; // Importa el modelo de cambios que se muestra y se conserva.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pruebas_GUI_Volar
{
    // Forms que avisa de conflicte i et permet resoldre o no el conflicte entre avions
    public partial class finestraConflictes : Form
    {
        private FlightPlanList llistaVols;
        private double distanciaSeguretat;
        private readonly List<FlightSpeedChangeData> cambiosVelocidad; // Comparte con la sesión el historial de cambios del protocolo.

        public finestraConflictes(FlightPlanList lista, double dSeg, string avions, List<FlightSpeedChangeData> cambiosVelocidad) // Recibe la lista de vuelos y el registro de la sesión.
        {
            InitializeComponent();

            // Guardem les dades als atributs
            llistaVols = lista;
            distanciaSeguretat = dSeg;
            this.cambiosVelocidad = cambiosVelocidad ?? new List<FlightSpeedChangeData>(); // Garantiza que cada resultado pueda registrarse.

            LabelConflicte.Text = "Hi ha conflicte entre els avions: " + avions + ". Vols solucionar-lo?";
        }

        private void FormConflictes_Load(object sender, EventArgs e)
        {
            
        }

        private void solucionarConflicte_Click(object sender, EventArgs e)
        {
            // Creem el detector amb les dades que tenim guardades als atributs
            ConflictDetector detector = new ConflictDetector(llistaVols, distanciaSeguretat);
            Dictionary<FlightPlan, double> velocitatsAnteriors = new Dictionary<FlightPlan, double>(); // Desa la velocitat anterior de cada avió abans de resoldre el conflicte.
            for (int i = 0; i < llistaVols.GetNPlanes(); i++) // Recorre tots els avions per conservar-ne la velocitat actual.
            {
                FlightPlan avio = llistaVols.GetFlightPlan(i); // Recupera l'avió de la posició actual.
                if (avio != null) velocitatsAnteriors[avio] = avio.GetVelocidad(); // Associa l'avió amb la seva velocitat anterior.
            }

            // Tornem els avions en conflicte a les posicions inicials abans de provar les velocitats.
            foreach (FlightPlan vuelo in detector.ConflictosDetectados())
            {
                vuelo.Restart();
            }

            // Executem el mètode que modifica les velocitats per evitar els xocs
            List<FlightPlan> avionesCambiados = detector.ResolverConflictos(); // Obté tots els avions als quals el protocol ha modificat la velocitat.
            StringBuilder mensaje = new StringBuilder(); // Agrupa tots els resultats en un únic missatge.
            if (avionesCambiados.Count == 0) // Comprueba si el protocolo no ha podido aplicar ningún cambio.
            {
                mensaje.Append("No se aplicaron cambios de velocidad a ningún avión."); // Informa que no hi ha velocitats modificades.
            }
            else // Prepara el detall de tots els avions modificats.
            {
                mensaje.AppendLine("Cambios de velocidad aplicados:"); // Afegeix el títol del resum.
                mensaje.AppendLine(); // Separa el títol dels detalls dels avions.
                for (int i = 0; i < avionesCambiados.Count; i++) // Recorre una sola vegada tots els avions modificats.
                {
                    FlightPlan avion = avionesCambiados[i]; // Recupera l'avió modificat actual.
                    double velocidadAnterior = velocitatsAnteriors[avion]; // Recupera la velocitat que tenia abans del protocol.
                    string companyia = string.IsNullOrWhiteSpace(avion.GetCompanyName()) ? "No especificada" : avion.GetCompanyName(); // Prepara el nom de companyia o un valor indicatiu.
                    string telefon = string.IsNullOrWhiteSpace(avion.GetCompanyTelephone()) ? "No disponible" : avion.GetCompanyTelephone(); // Prepara el telèfon o un valor indicatiu.
                    string correu = string.IsNullOrWhiteSpace(avion.GetCompanyEmail()) ? "No disponible" : avion.GetCompanyEmail(); // Prepara el correu o un valor indicatiu.
                    mensaje.AppendLine(string.Format("ID del avión: {0}", avion.Getid())); // Afegeix l'identificador de l'avió.
                    mensaje.AppendLine(string.Format("Velocidad anterior: {0:F2}", velocidadAnterior)); // Afegeix la velocitat prèvia al canvi.
                    mensaje.AppendLine(string.Format("Velocidad nueva: {0:F2}", avion.GetVelocidad())); // Afegeix la velocitat posterior al canvi.
                    mensaje.AppendLine(string.Format("Compañía: {0}", companyia)); // Afegeix el nom de la companyia.
                    mensaje.AppendLine(string.Format("Teléfono: {0}", telefon)); // Afegeix el telèfon de la companyia.
                    mensaje.AppendLine(string.Format("Email: {0}", correu)); // Afegeix el correu de la companyia.
                    if (i < avionesCambiados.Count - 1) mensaje.AppendLine(); // Separa les dades de cada avió dins del mateix resum.
                }
            }

            MessageBox.Show(mensaje.ToString(), "Resultado de la resolución", MessageBoxButtons.OK, MessageBoxIcon.Information); // Mostra tots els canvis en un únic popup.
            this.Close(); // Tanca la finestra de resolució després de mostrar el resultat.
        }

        private void noSolucionarConflicte_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
