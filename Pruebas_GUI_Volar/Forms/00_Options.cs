using FlightLib;
using FlightLib.Base_de_Datos; // Importa el modelo de cambios de velocidad compartido por los formularios.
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
        public FlightPlanList planList;                                                                         //  Creamos una lista vacia donde añadiremos los vuelos
        public FlightPlan vueloA;                                                                               //  Preparamos el objeto VueloA, sin inicializar datos
        public FlightPlan vueloB;                                                                               //  Preparamos el objeto VueloB, sin inicializar datos
        public double dSeg;                                                                                     //  Definimos la variable distancia de seguridad
        public double tCicl;                                                                                    //  Definimos la variable tiempo de ciclo
        public string EmailUsuarioActual { get; private set; }                                                  // Conserva el correo autenticado que identifica al propietario de la simulación.
        public List<FlightSpeedChangeData> CambiosVelocidad { get; private set; }                               // Comparte los cambios de velocidad de esta cuenta durante la sesión.
    //////////////////////////////////////////////////////////////    Constructor   ///////////////////////////////////////////////////////////////////
        public Options(string emailUsuarioActual)                                                               // Inicializa el menú con la identidad de la cuenta autenticada.
        {
            planList = new FlightPlanList();
            CambiosVelocidad = new List<FlightSpeedChangeData>();                                               // Inicia el registro para la cuenta que acaba de autenticarse.
            EmailUsuarioActual = emailUsuarioActual ?? string.Empty;                                            // Evita conservar un valor nulo como identidad del usuario.
            dSeg = 20;                                                                                          // Establece la distancia de seguridad predeterminada mostrada por el formulario.
            tCicl = 5;                                                                                          // Establece el tiempo de ciclo predeterminado mostrado por el formulario.
            InitializeComponent();                                                                              //  Iniciamos los componentes, esto siempre esta
        }
    ////////////////////////////////////////////////////////////     Metodos voids   ////////////////////////////////////////////////////////////////////////

        private void datosDeVueloToolStripMenuItem_Click(object sender, EventArgs e)                            //  Al Realizar Click en el boton Datos de vuelo
        {                                                                                                       //
            Datos_de_Vuelo Dv = new Datos_de_Vuelo(this);                                                       //  Creamos el objeto Datos de vuelo
            Dv.Show(this);                                                                                      //  Abrimos el Formulario Datos de Vuelo
        }                                                                                                       //
                                                                                                                //
        private void dSegYTCicloToolStripMenuItem_Click(object sender, EventArgs e)                             // Al Realizar Click en el boton definir ciclos
        {                                                                                                       //
            DSeg_TCiclo Dt = new DSeg_TCiclo(this);                                                             //  Creamos el objeto para definir ciclos
            Dt.Show(this);                                                                                      //  Abrimos el Formulario definir ciclos
        }                                                                                                       //
                                                                                                                //
        private void espacioAereoToolStripMenuItem_Click(object sender, EventArgs e)                            //  Al Realizar Click en el boton Espacio Aereo
        {                                                                                                       //
            _03_Espacio_Aereo Ea = new _03_Espacio_Aereo(this);                                                 //  Creamos el objeto Espacio Aereo
            Ea.Show(this);                                                                                      //  Abrimos el Formulario Espacio Aereo
        }                                                                                                       //
    }
}
