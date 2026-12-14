using FlightLib;
using FlightLib.Base_de_Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pruebas_GUI_Volar
{
    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////    Clase para gestionar el menu de Opciones   //////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public partial class Options : Form
    {
        public FlightPlanList planList;
        public FlightPlan vueloA;
        public FlightPlan vueloB;
        public double dSeg;
        public double tCicl;
        public string EmailUsuarioActual { get; private set; }
        public List<FlightSpeedChangeData> CambiosVelocidad { get; private set; }
    //////////////////////////////////////////////////////////////    Constructor   ///////////////////////////////////////////////////////////////////
        public Options(string emailUsuarioActual)
        {
            planList = new FlightPlanList();
            CambiosVelocidad = new List<FlightSpeedChangeData>();
            EmailUsuarioActual = emailUsuarioActual ?? string.Empty;
            dSeg = 20;
            tCicl = 5;
            InitializeComponent();
        }
    ////////////////////////////////////////////////////////////     Metodos voids   ////////////////////////////////////////////////////////////////////////

        private void datosDeVueloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Datos_de_Vuelo Dv = new Datos_de_Vuelo(this);
            Dv.Show(this);
        }

        private void dSegYTCicloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DSeg_TCiclo Dt = new DSeg_TCiclo(this);
            Dt.Show(this);
        }

        private void espacioAereoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _03_Espacio_Aereo Ea = new _03_Espacio_Aereo(this);
            Ea.Show(this);
        }
    }
}
