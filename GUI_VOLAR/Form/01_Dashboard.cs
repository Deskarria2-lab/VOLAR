using FlightLib;
using GUI_VOLAR.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ScrollBar;

namespace GUI_VOLAR
{
    public partial class FrmDashboard : Form
    {
        FrmLogin login; // Conserva la finestra d'inici de sessió que ha obert el dashboard.
        public FlightPlanList planList; // Emmagatzema els plans de vol configurats.
        public FlightPlan vueloA; // Conserva el pla de vol de l'avió A.
        public FlightPlan vueloB; // Conserva el pla de vol de l'avió B.
        public FlightPlan vueloSelecionado; // Conserva l'avió seleccionat actualment a la interfície.
        _03_Avisos av; // Referencia la finestra utilitzada per mostrar avisos.

        ////////////////////////////////////////////////////// Atributos de Configuracion /////////////////////////////////////////////////////
        public double dSeg; // Desa la distància mínima de seguretat entre avions.
        public double tCicl; // Desa la durada de cada cicle de simulació.
        int cont; // Indica quin dels dos avions s'està configurant.
        MethodChecker checker; // Valida les dades introduïdes per l'usuari.
        GesitonFicheros reader; // Llegeix i desa plans de vol en fitxers.
        ////////////////////////////////////////////////////// Atributos Datos de Vuelo //////////////////////////////////////////////////////
        string id; // Desa l'identificador del vol introduït al formulari.
        double vel; // Desa la velocitat introduïda per al vol.
        double xo; // Desa la coordenada X inicial introduïda.
        double yo; // Desa la coordenada Y inicial introduïda.
        double xf; // Desa la coordenada X final introduïda.
        double yf; // Desa la coordenada Y final introduïda.
        ////////////////////////////////////////////////////// Atributos Simulacion /////////////////////////////////////////////////////////
        private readonly List<FlightPlan> volsCarregats; // Manté els vols que participen a la simulació activa.
        Timer reloj = new Timer { Interval = 33 }; // Actualitza la simulació cada 33 mil·lisegons quan està en marxa.
        readonly Stack<Position[]> positions; // Desa les posicions anteriors per poder desfer cicles.
        bool aviones_cargados; // Indica si s'han definit o carregat els avions.
        bool conf_cargada; // Indica si s'ha desat la configuració de simulació.
        bool datos_cargados; // Indica si els vols ja s'han preparat per executar la simulació.
        ConflictDetector conflictDetector; // Detecta i resol conflictes segons la distància de seguretat.
        bool conflicto; // Indica si hi ha conflictes detectats.
        List<FlightPlan> vuelosEnConflicto; // Guarda els vols implicats en conflictes.
        public FlightPlanList vuelosSolucionados { get; set; } // Exposa els plans de vol després de resoldre conflictes.

        // Inicialitza els serveis, les dades per defecte i l'estat dels controls del dashboard.
        public FrmDashboard(FrmLogin login)
        {
            InitializeComponent(); // Crea els controls definits al dissenyador.
            ConfigurarGrid(); // Prepara les columnes i les opcions de la graella de vols.
            positions = new Stack<Position[]>(); // Crea l'historial de posicions per desfer moviments.
            reader = new GesitonFicheros(); // Crea el gestor per importar i exportar plans.
            this.planList = new FlightPlanList(); // Inicialitza la llista principal de plans de vol.
            this.checker = new MethodChecker(); // Inicialitza el validador de dades.
            this.login = login; // Guarda la finestra d'inici de sessió rebuda.
            this.volsCarregats = new List<FlightPlan>(); // Inicialitza la llista de vols de la simulació.
            cont = 1; // Selecciona l'avió A com a opció inicial de configuració.
            Frm_Editor_Aviones.Visible = true; // Mostra inicialment el panell d'edició d'avions.
            Frm_Radar_Panel.VueloSeleccionado += Radar_VueloSeleccionado; // Sincronitza la selecció del radar amb la graella.
            Frm_DataGrid.CellEndEdit += Frm_DataGrid_CellEndEdit; // Valida els canvis de velocitat editats a la graella.
            Frm_Dist_Text.Text = "50"; // Estableix la distància de seguretat inicial.
            Frm_Time_Text.Text = "5"; // Estableix el temps inicial de cada cicle.
            reloj.Tick += Reloj_Tick; // Connecta el temporitzador amb l'avanç d'un cicle.

            aviones_cargados = false; // Indica que encara no s'han carregat avions.
            conf_cargada = false; // Indica que la configuració encara no està desada.
            datos_cargados = false; // Indica que la simulació encara no s'ha preparat.
            conflicto = false; // Comença sense cap conflicte detectat.
            vuelosEnConflicto = new List<FlightPlan>(); // Inicialitza la llista de vols conflictius.

            Frm_S_Cargar_Button.Enabled = false; // Impedeix carregar avions abans de configurar vols i paràmetres.
            Frm_S_Start_Button.Enabled = false; // Impedeix iniciar la simulació abans de carregar les dades.
            Frm_S_UnCiclo.Enabled = false; // Impedeix avançar cicles abans de carregar les dades.
            Frm_S_Restart_Button.Enabled = false; // Impedeix reiniciar una simulació encara no carregada.
            Frm_S_Stop_Button.Enabled = false; // Impedeix aturar una simulació que encara no s'ha iniciat.
            Frm_S_PasoAnterior.Enabled = false; // Impedeix desfer passos abans de tenir-ne l'historial.
            Frm_S_Download_Button.Enabled = false; // Impedeix exportar abans de tenir plans de vol.
        }

        // Tanca l'aplicació quan l'usuari activa l'opció de sortida.
        private void FrmExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Tanca l'aplicació quan l'usuari prem el botó de sortida.
        }
        // Mostra el panell d'edició dels paràmetres dels avions.
        private void Frm_Editor_Button_Click(object sender, EventArgs e)
        {
            Frm_Editor_Aviones.Visible = true; // Mostra el panell per editar els avions.
        }

        private void Frm_Config_Button_Click(object sender, EventArgs e)
        {
            // Aquest esdeveniment queda reservat per a futures opcions de configuració i dades d'usuari.
        }

        private void Frm_Help_Click(object sender, EventArgs e)
        {
            // Aquest esdeveniment queda reservat per obrir una futura guia d'ajuda en PDF.
        }
        // Selecciona l'avió A i neteja els camps abans de configurar-lo.
        private void Frm_Conf_AvionA_Button_Click(object sender, EventArgs e)
        {
            cont = 1; // Indica que s'està configurant l'avió A.
            Frm_Editor_Aviones.Visible = true; // Mostra el panell de configuració.
            Frm_Avion_Label.Text = "Avion A:"; // Identifica el formulari com a configuració de l'avió A.
            Frm_ID_Text.Text = null; // Neteja el camp de l'identificador.
            Frm_Vel_Text.Text = null; // Neteja el camp de la velocitat.
            Frm_X0_Text.Text = null; // Neteja el camp de la coordenada inicial X.
            Frm_Y0_Text.Text = null; // Neteja el camp de la coordenada inicial Y.
            Frm_Xf_Text.Text = null; // Neteja el camp de la coordenada final X.
            Frm_Yf_Text.Text = null; // Neteja el camp de la coordenada final Y.

        }

        // Selecciona l'avió B i neteja els camps abans de configurar-lo.
        private void Frm_Conf_AvionB_Button_Click(object sender, EventArgs e)
        {
            cont = 2; // Indica que s'està configurant l'avió B.
            Frm_Editor_Aviones.Visible = true; // Mostra el panell de configuració.
            Frm_Avion_Label.Text = "Avion B:"; // Identifica el formulari com a configuració de l'avió B.
            Frm_ID_Text.Text = null; // Neteja el camp de l'identificador.
            Frm_Vel_Text.Text = null; // Neteja el camp de la velocitat.
            Frm_X0_Text.Text = null; // Neteja el camp de la coordenada inicial X.
            Frm_Y0_Text.Text = null; // Neteja el camp de la coordenada inicial Y.
            Frm_Xf_Text.Text = null; // Neteja el camp de la coordenada final X.
            Frm_Yf_Text.Text = null; // Neteja el camp de la coordenada final Y.
        }

        // Llegeix, valida i desa les dades del vol seleccionat al formulari.
        private void Frm_Conf_Save_Button_Click(object sender, EventArgs e)
        {
            try                                                                         //  En caso que no haya ningun error de formato
            {
                id = Frm_ID_Text.Text;                                                        //  La variable ID tiene los datos introducidos en IdBox
                vel = Convert.ToDouble(Frm_Vel_Text.Text);                                    //  La variable vel tiene los datos introducidos en VelBox
                xo = Convert.ToDouble(Frm_X0_Text.Text);                                      //  La variable xo tiene los datos introducidos en XoBox
                yo = Convert.ToDouble(Frm_Y0_Text.Text);                                      //  La variable yo tiene los datos introducidos en YoBox;
                xf = Convert.ToDouble(Frm_Xf_Text.Text);                                      //  La variable xf tiene los datos introducidos en XfBox;
                yf = Convert.ToDouble(Frm_Yf_Text.Text);                                      //  La variable yf tiene los datos introducidos en YfBox;

                if (checker.check_id(id) != "0")                                        //  Si el checker del Id no devuelve un okey
                {                                                                       //
                    av = new _03_Avisos(checker.check_id(id), conflicto, vuelosEnConflicto, dSeg);                           //  Crea la ventana de avisos con los datos del checker
                    av.ShowDialog(this);                                                      //  Abre la ventana de avisos
                }                                                                       //
                else if (checker.check_vel(vel) != "0")                                 //  Si el checker de la velocidad no devuelve un okey
                {                                                                       //
                    av = new _03_Avisos(checker.check_vel(vel), conflicto, vuelosEnConflicto, dSeg);                        //  Crea la ventana de avisos con los datos del checker;
                    av.ShowDialog(this);                                                      //  Abre la ventana de avisos
                }                                                                       //
                else if (checker.check_pos(xo, yo, xf, yf) != "0")                      //  Si el checker de las posiciones no devuelve un okey
                {                                                                       //
                    av = new _03_Avisos(checker.check_pos(xo, yo, xf, yf), conflicto, vuelosEnConflicto, dSeg);  //  Crea la ventana de avisos con los datos del checker
                    av.ShowDialog(this);                                                //  Abre la ventana de avisos
                }                                                                       //
                else                                                                    //  Si todo esta en orden
                {                                                                       //  
                    if (cont == 1)                                                      //  Si el contador esta en 1
                    {                                                                   //
                        if (vueloA != null) // Actualitza la informació de l'avió A si ja s'havia creat.
                        {
                            vueloA.ActualizarVuelo(vueloA, id,
                            vel,
                            xo,
                            yo,
                            xf,
                            yf);
                        }
                        vueloA = new FlightPlan                                    //  Le damos los datos pertinentes al vueloA
                            (id,                                                        //  Su ID
                            xo,                                                         //  Su Vel
                            yo,                                                         //  Su xo
                            xf,                                                         //  Su yo
                            yf,                                                         //  Su xf
                            vel);                                                       //  Su yf
                        planList.AddFlightPlan(vueloA); // Desa el pla de l'avió A a la llista principal.
                        av = new _03_Avisos("El Vuelo A esta creado!", conflicto, vuelosEnConflicto, dSeg);                  //  Crea la ventana de avisando del vuelo creado
                        av.ShowDialog(this);                                                  //  Abre la ventana de avisos
                        aviones_cargados = true; // Indica que ja hi ha dades d'avions disponibles.
                    }                                                                   //
                    else if (cont == 2)                                                 //  Si el contador esta en 2
                    {
                        if (vueloB != null) // Actualitza la informació de l'avió B si ja s'havia creat.
                        {
                            vueloB.ActualizarVuelo(vueloB, id,
                            vel,
                            xo,
                            yo,
                            xf,
                            yf);
                        }
                        vueloB = new FlightPlan                                    //  Le damos los datos pertinentes al vueloA
                            (id,                                                        //  Su ID
                            xo,                                                         //  Su Vel
                            yo,                                                         //  Su xo
                            xf,                                                         //  Su yo
                            yf,                                                         //  Su xf
                            vel);                                                       //  Su yf
                        planList.AddFlightPlan(vueloB); // Desa el pla de l'avió B a la llista principal.
                        av = new _03_Avisos("El Vuelo B esta creado!", conflicto, vuelosEnConflicto, dSeg);                  //  Crea la ventana de avisando del vuelo creado
                        av.ShowDialog(this);                                                  //  Abre la ventana de avisos
                        aviones_cargados = true; // Indica que ja hi ha dades d'avions disponibles.
                    }
                    if (conf_cargada && aviones_cargados) // Activa les accions de simulació quan hi ha configuració i avions.
                    {
                        Frm_S_Cargar_Button.Enabled = true;
                        Frm_S_Start_Button.Enabled = true;
                        Frm_S_UnCiclo.Enabled = true;
                        Frm_S_Restart_Button.Enabled = true;
                        Frm_S_Stop_Button.Enabled = true;
                        Frm_S_PasoAnterior.Enabled = true;
                        Frm_S_Download_Button.Enabled = true;
                    }
                }                                                                       //
            }
            catch (FormatException)                                                    //  En Caso de error de formato
            {
                av = new _03_Avisos(                                                    //  Crea la ventana avisando
                    "No se han introducido los datos con su formato correcto!", conflicto, vuelosEnConflicto, dSeg);        //  Que los datos introducidos no son correctos
                av.ShowDialog(this);                                                          //  Muestra esta ventana//
            }
        }

        // Llegeix i valida la distància de seguretat i el temps de cicle de la simulació.
        private void Frm_Conf_Save_DS_Button_Click(object sender, EventArgs e)
        {
            try 
            {
                dSeg = Convert.ToDouble(Frm_Dist_Text.Text);                                  //  Guardamos los datos introducidos en DistBox
                tCicl = Convert.ToDouble(Frm_Time_Text.Text);                                 //  Guardamos los datos introducidos en TimeBox
                                                                                              //
                if (checker.check_dseg(dSeg) != "0")                                    //  En caso que no tengamos un okey con el checker dist seguridad
                {                                                                       //
                    av = new _03_Avisos(checker.check_dseg(dSeg), conflicto, vuelosEnConflicto, dSeg);                       //  Crea la ventana de avisos con los datos del checker
                    av.ShowDialog(this);                                                      //  Abre la ventana de avisos
                }                                                                       //
                else if (checker.check_tcicl(tCicl) != "0")                             //  En caso que no tengamos un okey con el checker tiempo de ciclo
                {                                                                       //
                    av = new _03_Avisos(checker.check_tcicl(tCicl), conflicto, vuelosEnConflicto, dSeg);                     //  Crea la ventana de avisos con los datos del checker
                    av.ShowDialog(this);                                                      //  Abre la ventana de avisos
                }                                                                       //
                else                                                                    //  Si todo esta bien
                {                                                                       //
                    av = new _03_Avisos("Datos de simulacion Guardados!", conflicto, vuelosEnConflicto, dSeg);              //  Crea la ventana de avisos indicando que los datos para la simulacion estan bien guardados
                    av.ShowDialog(this);                                                      //  Abre la ventana de avisos
                    conf_cargada = true; // Indica que els paràmetres de simulació ja són vàlids.
                    Frm_Radar_Panel.DistanciaSeguridad = dSeg; // Actualitza al radar la distància de seguretat configurada.
                }
                if(conf_cargada && aviones_cargados) // Permet preparar la simulació quan s'han configurat vols i paràmetres.
                {
                    Frm_S_Cargar_Button.Enabled = true;
                }
            }
            catch 
            {
                av = new _03_Avisos(                                                    //  Crea la ventana avisando
                    "No se han introducido los datos con su formato correcto!", conflicto, vuelosEnConflicto, dSeg);        //  Que los datos introducidos no son correctos
                av.ShowDialog(this);
            }

        }

        // Omple el formulari amb dades de prova de l'avió que s'està configurant.
        private void Frm_Conf_Auto_Button_Click(object sender, EventArgs e)
        {
            if(cont == 1) // Carrega les dades de prova de l'avió A quan aquest és l'avió seleccionat.
            {
                Frm_ID_Text.Text = "AA1234";
                Frm_Vel_Text.Text = "50";
                Frm_X0_Text.Text = "0";
                Frm_Y0_Text.Text = "0";
                Frm_Xf_Text.Text = "590";
                Frm_Yf_Text.Text = "590";
            }
            if(cont == 2) // Carrega les dades de prova de l'avió B quan aquest és l'avió seleccionat.
            {
                Frm_ID_Text.Text = "AA4567";
                Frm_Vel_Text.Text = "50";
                Frm_X0_Text.Text = "590";
                Frm_Y0_Text.Text = "0";
                Frm_Xf_Text.Text = "0";
                Frm_Yf_Text.Text = "590";
            }
        }

        // Permet seleccionar un fitxer i carregar-ne els plans de vol.
        private void Frm_Conf_File_Button_Click(object sender, EventArgs e)
        {
            // Obre un selector de fitxers i el tanca automàticament quan acaba l'operació.
            using (OpenFileDialog selector = new OpenFileDialog())
            {
                selector.Title = "Selecciona el fitxer de vols";
                selector.Filter =
                    "Fitxers de text (*.txt)|*.txt|" +
                    "Fitxers CSV (*.csv)|*.csv|" +
                    "Tots els fitxers (*.*)|*.*";

                if (selector.ShowDialog() != DialogResult.OK) // Comprova si l'usuari ha confirmat la selecció.
                {
                    return; // Surt sense carregar res si s'ha cancel·lat el selector.
                }
                reader.GestionarFicheros(selector.FileName); // Llegeix el fitxer que s'ha seleccionat.
                planList = reader.CargarVuelosDesdeFichero(); // Converteix les dades del fitxer en plans de vol.
                av = new _03_Avisos(reader.EstadoFichero(), conflicto, vuelosEnConflicto, dSeg); // Prepara un avís amb el resultat de la lectura.
                aviones_cargados = true; // Indica que ja s'han carregat els avions.
                if (conf_cargada && aviones_cargados) // Activa els controls de simulació si ja hi ha paràmetres vàlids.
                {
                    Frm_S_Cargar_Button.Enabled = true;
                    Frm_S_Start_Button.Enabled = true;
                    Frm_S_UnCiclo.Enabled = true;
                    Frm_S_Restart_Button.Enabled = true;
                    Frm_S_Stop_Button.Enabled = true;
                    Frm_S_PasoAnterior.Enabled = true;
                    Frm_S_Download_Button.Enabled = true;
                }
                av.ShowDialog(this); // Mostra el resultat de carregar el fitxer.
            }
        }
        ///////////////////////////////////////////// Control de simulació i moviment dels avions /////////////////////////////////////
        
        // Guarda les posicions actuals dels vols per permetre desfer un cicle.
        public void GuardarPosiciones() 
        {
            // Crea una còpia de les posicions actuals per poder desfer un cicle.
            Position[] foto = new Position[volsCarregats.Count];
            for (int i = 0; i < foto.Length; i++) // Recorre tots els avions per guardar-ne la posició.
            {
                foto[i] = volsCarregats[i].GetcurrentPosition(); // Desa la posició actual de l'avió a la còpia.
            }
            positions.Push(foto); // Afegeix la còpia a l'historial de posicions.
        }

        // Restaura les posicions guardades del cicle anterior i refresca la interfície.
        public void DeshacerPaso() 
        {
            if (positions.Count == 0) return; // No pot desfer cap pas si l'historial és buit.

            reloj.Stop(); // Atura la simulació abans de restaurar les posicions.
            Position[] foto = positions.Pop(); // Recupera l'última còpia desada.
            for (int i = 0; i < foto.Length && i < volsCarregats.Count; i++) // Recorre només les posicions i avions disponibles.
            {
                volsCarregats[i].SetcurrentPosition(foto[i]); // Restaura la posició anterior de cada avió.
            }
            Frm_Radar_Panel.Invalidate(); // Redibuixa el radar amb les posicions restaurades.
            ActualizarGrid(); // Actualitza la graella amb les posicions restaurades.
        }
        // Mou els avions un cicle i actualitza el radar i la graella.
        public void AvanzarCiclo() 
        {
            bool mov = false;
            foreach (FlightPlan plan in volsCarregats) // Comprova si algun avió encara no ha arribat al destí.
            {
                if (!plan.HasArrived()){ mov = true; break; } // Marca que hi ha moviment pendent i deixa de comprovar avions.
            }

            if (!mov) return; // No avança la simulació si tots els avions ja han arribat.
            GuardarPosiciones(); // Desa les posicions abans de moure els avions.
            foreach (FlightPlan plan in volsCarregats) // Recorre els avions carregats a la simulació.
            {
                plan.Mover(tCicl); // Mou l'avió durant el temps de cicle configurat.
            }
            Frm_Radar_Panel.Invalidate(); // Redibuixa al radar les noves posicions.
            ActualizarGrid(); // Actualitza la informació de la graella.
        }
        // Avança la simulació cada vegada que el temporitzador genera un tic.
        private void Reloj_Tick(object sender, EventArgs e) 
        {
            AvanzarCiclo(); // Avança un cicle quan el temporitzador genera un tic.
        }
        // Carrega els plans a la simulació, inicialitza la detecció de conflictes i prepara la graella.
        private void Frm_S_Cargar_Button_Click(object sender, EventArgs e)
        {
            Frm_Radar_Panel.Vuelos.Clear(); // Elimina del radar els avions carregats anteriorment.
            volsCarregats.Clear(); // Buida la llista d'avions de la simulació.
            positions.Clear(); // Neteja l'historial de posicions anterior.
            for (int i = 0; i < 10; i++) // Recorre els espais de plans de vol disponibles.
            {
                FlightPlan plan = planList.GetFlightPlan(i); // Recupera el pla de vol de la posició actual.
                if (planList.GetFlightPlan(i) != null) // Continua només si hi ha un avió configurat.
                {
                    plan.Restart(); // Retorna l'avió a la posició inicial.
                    volsCarregats.Add(plan); // Afegeix l'avió a la llista de simulació.
                    Frm_Radar_Panel.Vuelos.Add(plan); // Afegeix l'avió a la col·lecció que dibuixa el radar.
                }
            }
            conflictDetector = new ConflictDetector(planList, dSeg); // Crea el detector amb la distància de seguretat actual.
            Frm_Radar_Panel.Invalidate(); // Redibuixa els avions al radar.
            GuardarPosiciones(); // Desa les posicions inicials per permetre desfer un pas.
            CargarGrid(); // Mostra els avions carregats a la graella.
            datos_cargados = true; // Indica que la simulació ja té les dades preparades.
            if (datos_cargados) // Habilita els controls un cop els avions ja són a punt per simular.
            {
                Frm_S_Start_Button.Enabled = true;
                Frm_S_UnCiclo.Enabled = true;
                Frm_S_Restart_Button.Enabled = true;
                Frm_S_Stop_Button.Enabled = true;
                Frm_S_PasoAnterior.Enabled = true;
                Frm_S_Download_Button.Enabled = true;
            }
        }

        // Avança manualment un únic cicle de la simulació.
        private void Frm_S_UnCiclo_Click(object sender, EventArgs e)
        {
            simulacion.AvanzarCiclo(); // Avança manualment un sol cicle de la simulació.
        }

        // Inicia l'avanç automàtic de la simulació.
        private void Frm_S_Start_Button_Click(object sender, EventArgs e)
        {
            simulacion.Iniciar(); // Inicia el temporitzador que mou els avions periòdicament.
        }

        // Pausa l'avanç automàtic de la simulació.
        private void Frm_S_Stop_Button_Click(object sender, EventArgs e)
        {
            simulacion.Parar(); // Atura el temporitzador i pausa el moviment dels avions.
        }

        // Reinicia les posicions i velocitats dels avions carregats.
        private void Frm_S_Restart_Button_Click(object sender, EventArgs e)
        {
            //reloj.Stop(); // Atura la simulació abans de reiniciar-la.
            //positions.Clear(); // Esborra les posicions guardades de la simulació anterior.

            //foreach (FlightPlan plan in volsCarregats) // Reinicia cada avió que participa en la simulació.
            //{
            //    plan.Restart(); // Torna l'avió a la seva posició inicial.
            //    plan.SetVelocidad(plan.GetVelocidadInicial()); // Recupera la velocitat inicial de l'avió.

            //}
            simulacion.ReiniciarSimulacion();
            Frm_Radar_Panel.Invalidate(); // Redibuixa el radar després del reinici.
            ActualizarGrid(); // Actualitza la graella amb les dades reiniciades.
        }

        // Desfà l'últim cicle de simulació.
        private void Frm_S_PasoAnterior_Click(object sender, EventArgs e)
        {
            simulacion.DeshacerPaso(); // Restaura les posicions del pas anterior.
        }

        // Sincronitza la selecció d'un avió al radar amb la fila de la graella.
        private void Radar_VueloSeleccionado(object sender, FlightPlan plan) 
        {
            vueloSelecionado = plan; // Desa quin avió s'ha seleccionat al radar.
            SeleccionarEnGrid(plan); // Selecciona també la fila corresponent a la graella.
        }

        // Actualitza la graella i el radar perquè reflecteixin l'estat actual dels vols.
        public void RefrescarVista()
        {
            ActualizarGrid(); // Refresca les dades de la graella.
            Frm_Radar_Panel.Invalidate(); // Demana al radar que torni a dibuixar-se.
        }


        // Aplica als plans actius i principals les velocitats modificades per la resolució de conflictes.
        public void AplicarVelocidades(List<FlightPlan> vuelosModificados)
        {
            if (vuelosModificados == null) return; // Surt si no s'ha rebut cap llista de velocitats modificades.

            // Actualizamos los vuelos que están cargados en la simulación
            foreach (FlightPlan original in volsCarregats) // Recorre els avions que ja són a la simulació.
            {
                FlightPlan modificado = vuelosModificados.FirstOrDefault(
                    v => v.Getid() == original.Getid()
                ); // Cerca el vol modificat amb el mateix identificador.

                if (modificado != null) // Actualitza només si s'ha trobat una versió modificada.
                {
                    original.SetVelocidad(modificado.GetVelocidad()); // Aplica la nova velocitat a l'avió carregat.
                }
            }

            // Actualizamos también los vuelos de la lista principal
            for (int i = 0; i < 10; i++) // Recorre els plans de vol de la llista principal.
            {
                FlightPlan original = planList.GetFlightPlan(i); // Recupera el pla de la posició actual.

                if (original == null) continue; // Salta la posició si no conté cap pla de vol.

                FlightPlan modificado = vuelosModificados.FirstOrDefault(
                    v => v.Getid() == original.Getid()
                ); // Cerca la versió modificada que correspon al mateix identificador.

                if (modificado != null) // Actualitza només els plans que apareixen a la llista modificada.
                {
                    original.SetVelocidad(modificado.GetVelocidad()); // Desa la velocitat nova al pla principal.
                }
            }

            // Actualizamos la interfaz
            RefrescarVista(); // Mostra a la interfície les velocitats actualitzades.
        }

        // Demana al detector que resolgui els conflictes i retorna els vols modificats.
        public List<FlightPlan> ResolverConflictos()
        {
            if (conflictDetector == null) // Evita resoldre conflictes abans de crear el detector.
                return new List<FlightPlan>();

            List<FlightPlan> cambiados = conflictDetector.ResolverConflictos(); // Demana al detector que ajusti les velocitats necessàries.

            // Actualizamos la tabla y el radar
            ActualizarGrid(); // Actualitza la graella amb els canvis del detector.

            // Volvemos a comprobar los conflictos
            vuelosEnConflicto = conflictDetector.ConflictosDetectados(); // Torna a calcular quins vols continuen en conflicte.
            vuelosEnConflicto = conflictDetector.ConflictosDetectados(); // Actualitza de nou la llista de conflictes detectats.

            conflicto = vuelosEnConflicto.Count > 0; // Indica si encara queda algun conflicte.

            PintarConflictos(vuelosEnConflicto); // Ressalta a la graella els avions que encara tenen conflictes.

            Frm_Radar_Panel.Invalidate(); // Redibuixa el radar amb els canvis aplicats.

            return cambiados; // Retorna els avions als quals s'ha modificat la velocitat.
        }

        ///////////////////////////////////////////// Configuració i actualització de la graella ////////////////////////////////////
        // Crea les columnes, estableix l'edició permesa i millora el dibuix de la graella.
        public void ConfigurarGrid() 
        {
            Frm_DataGrid.Columns.Clear(); // Elimina les columnes actuals abans de configurar la graella.
            Frm_DataGrid.Columns.Add("ColId", "ID"); // Afegeix la columna de l'identificador.
            Frm_DataGrid.Columns.Add("ColIni", "Pos. Inicial"); // Afegeix la columna de la posició inicial.
            Frm_DataGrid.Columns.Add("ColFin", "Pos. Final"); // Afegeix la columna de la posició final.
            Frm_DataGrid.Columns.Add("ColAct", "Pos. Actual"); // Afegeix la columna de la posició actual.
            Frm_DataGrid.Columns.Add("colVel", "Velocidad"); // Afegeix la columna de la velocitat.

            foreach (DataGridViewColumn columna in Frm_DataGrid.Columns) // Recorre les columnes per bloquejar-les per defecte.
            {
                columna.ReadOnly = true; // Impedeix l'edició de la columna actual.
            }

            // Solo velocidad editable
            Frm_DataGrid.Columns["colVel"].ReadOnly = false; // Permet editar la velocitat, mantenint les altres columnes bloquejades.
            Frm_DataGrid.AllowUserToAddRows = false; // Evita que s'afegeixin files que no corresponguin a vols.
            Frm_DataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Selecciona la fila sencera quan s'hi fa clic.
            Frm_DataGrid.MultiSelect = false; // Limita la selecció a una sola fila.
            Frm_DataGrid.DefaultCellStyle.SelectionBackColor = Color.Orange; // Defineix el color de fons de la fila seleccionada.
            Frm_DataGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(10, 20, 40); // Defineix el color del text seleccionat.
            Frm_DataGrid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.Orange; // Manté el color de selecció a les files alternes.
            Frm_DataGrid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(10, 20, 40); // Manté el text llegible a les files alternes seleccionades.

            // Activa el doble buffer per reduir el parpelleig quan es refresca la graella.
            typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(Frm_DataGrid, true, null);
        }

        // Crea una fila per a cada avió carregat i mostra les seves dades a la graella.
        public void CargarGrid() 
        {
            Frm_DataGrid.Columns.Clear(); // Neteja les columnes per reconstruir la graella de vols.
            if(Frm_DataGrid.Columns.Count == 0 ) ConfigurarGrid(); // Crea les columnes si encara no estan configurades.
            foreach (FlightPlan plan in volsCarregats) // Afegeix a la graella cada avió carregat a la simulació.
            {
                int n = Frm_DataGrid.Rows.Add(); // Crea una fila nova per a l'avió.
                DataGridViewRow fila = Frm_DataGrid.Rows[n]; // Recupera la fila que s'acaba de crear.
                fila.Tag = plan; // Enllaça la fila amb el pla de vol de l'avió.

                Position ini = plan.GetinitialPosition(), fin = plan.GetfinalPosition();
                fila.Cells["colId"].Value = plan.Getid(); // Mostra l'identificador del vol.
                fila.Cells["colIni"].Value = $"({ini.GetX():0}, {ini.GetY():0})"; // Mostra les coordenades inicials.
                fila.Cells["colFin"].Value = $"({fin.GetX():0}, {fin.GetY():0})"; // Mostra les coordenades del destí.
                fila.Cells["colVel"].Value =plan.GetVelocidad().ToString("0"); // Mostra la velocitat actual.
                if (!fila.Cells["colVel"].IsInEditMode) // Evita sobreescriure una velocitat que s'està editant.
                {
                    fila.Cells["colVel"].Value = plan.GetVelocidad().ToString("0"); // Actualitza la velocitat visible de la fila.
                }
            }
            ActualizarGrid(); // Omple també les posicions actuals i revisa els conflictes.

            vuelosEnConflicto = conflictDetector.ConflictosDetectados(); // Calcula els conflictes dels avions carregats.

            // Colorear filas
            PintarConflictos(vuelosEnConflicto); // Ressalta les files dels avions en conflicte.
            if(vuelosEnConflicto != null) // Mostra l'avís quan el detector retorna una llista de conflictes.
            {
                conflicto = true; // Indica que s'han detectat conflictes.
                av = new _03_Avisos("Hay conflictos! Desea intentar solucionar los conflictos?", conflicto, vuelosEnConflicto, dSeg); // Prepara l'avís per a l'usuari.
                av.ShowDialog(this); // Mostra l'avís sobre els conflictes detectats.
            }
        }

        // Refresca les posicions i velocitats visibles i actualitza els indicadors de conflicte.
        public void ActualizarGrid()
        {
            foreach (DataGridViewRow fila in Frm_DataGrid.Rows) // Actualitza cada fila de la graella.
            {
                FlightPlan plan = fila.Tag as FlightPlan; // Recupera el pla de vol associat a la fila.
                if (plan == null) continue; // Salta la fila si no està associada a cap avió.

                Position act = plan.GetcurrentPosition(); // Obté la posició actual de l'avió.

                // Actualizar posición actual
                fila.Cells["colAct"].Value = // Escriu les coordenades actuals a la columna corresponent.
                    $"({act.GetX():0.0}, {act.GetY():0.0})";

                // Actualizar velocidad
                if (!fila.Cells["colVel"].IsInEditMode) // No altera la cel·la mentre l'usuari l'està editant.
                {
                    fila.Cells["colVel"].Value = // Actualitza la velocitat mostrada a la graella.
                        plan.GetVelocidad().ToString("0.##");
                }
            }

            ActualizarConflictosGrid(); // Actualitza els colors de les files segons els conflictes actuals.
        }

        // Selecciona la fila de la graella que correspon al pla de vol indicat.
        public void SeleccionarEnGrid(FlightPlan plan)
        {
            Frm_DataGrid.ClearSelection(); // Desselecciona la fila activa abans de buscar la nova.

            if (plan == null) return; // Surt si no s'ha proporcionat cap avió.

            foreach (DataGridViewRow fila in Frm_DataGrid.Rows) // Busca la fila vinculada al pla de vol indicat.
            {
                if (ReferenceEquals(fila.Tag, plan)) // Comprova que la fila correspon exactament a aquest avió.
                {
                    fila.Selected = true; // Selecciona la fila de l'avió.
                    Frm_DataGrid.CurrentCell = fila.Cells[0]; // Situa la cel·la activa a la primera columna.

                    vueloSelecionado = plan; // Actualitza l'avió seleccionat al formulari.
                    Frm_Radar_Panel.Seleccionado = plan; // Sincronitza la selecció del radar.

                    // Mostrar la fila seleccionada
                    Frm_DataGrid.FirstDisplayedScrollingRowIndex = fila.Index; // Desplaça la graella fins a mostrar la fila.

                    return; // Acaba la cerca després de trobar l'avió.
                }
            }
        }

        // Actualitza la selecció del radar quan l'usuari selecciona una fila de la graella.
        private void Frm_DataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignora els clics sobre la capçalera o fora de les files.

            FlightPlan avion = Frm_DataGrid.Rows[e.RowIndex].Tag as FlightPlan; // Recupera l'avió associat a la fila clicada.
            vueloSelecionado = avion; // Desa l'avió seleccionat al formulari.
            Frm_Radar_Panel.Seleccionado = avion; // Actualitza la selecció que es mostra al radar.
            
            DataGridViewRow filaSeleccionada = Frm_DataGrid.Rows[e.RowIndex]; // Recupera la fila per personalitzar-ne la selecció.
            filaSeleccionada.DefaultCellStyle.SelectionBackColor = Color.Orange; // Ressalta el fons de la fila seleccionada.
            filaSeleccionada.DefaultCellStyle.SelectionForeColor = Color.FromArgb(10, 20, 40); // Ajusta el color del text seleccionat.
        }

        // Ressalta amb colors les files dels avions inclosos a la llista de conflictes.
        private void PintarConflictos(IEnumerable<FlightPlan> vuelosEnConflicto)
        {
            // Primero restauramos el color normal de todas las filas
            foreach (DataGridViewRow fila in Frm_DataGrid.Rows) // Restaura primer l'estil de selecció de totes les files.
            {
                fila.DefaultCellStyle.SelectionBackColor = Color.Orange; // Restaura el fons de selecció habitual.
                fila.DefaultCellStyle.SelectionForeColor = Color.FromArgb(10, 20, 40); // Restaura el color de text de selecció habitual.
            }

            // Pintamos de rojo los aviones implicados en conflictos
            foreach (DataGridViewRow fila in Frm_DataGrid.Rows) // Recorre les files per identificar els avions en conflicte.
            {
                FlightPlan plan = fila.Tag as FlightPlan; // Recupera el pla associat a la fila.

                if (plan == null) continue; // Salta les files sense cap pla de vol associat.

                if (vuelosEnConflicto.Any(v => ReferenceEquals(v, plan))) // Comprova si aquest avió forma part d'algun conflicte.
                {
                    fila.DefaultCellStyle.BackColor = Color.Red; // Pinta de vermell el fons de l'avió en conflicte.
                    fila.DefaultCellStyle.ForeColor = Color.White; // Canvia el text a blanc per mantenir-ne el contrast.

                    // Conservamos el naranja cuando el usuario selecciona la fila
                    fila.DefaultCellStyle.SelectionBackColor = Color.Orange; // Conserva el ressaltat quan la fila conflictiva està seleccionada.
                    fila.DefaultCellStyle.SelectionForeColor = Color.FromArgb(10, 20, 40); // Manté el text llegible en seleccionar-la.
                }
            }
        }

        // Valida i aplica el canvi de velocitat editat a una fila de la graella.
        private void Frm_DataGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignora l'esdeveniment si no correspon a una fila de dades.

            if (Frm_DataGrid.Columns[e.ColumnIndex].Name == "colVel") // Valida només les modificacions de la columna de velocitat.
            {
                DataGridViewRow fila = Frm_DataGrid.Rows[e.RowIndex]; // Recupera la fila que s'ha editat.

                FlightPlan plan = fila.Tag as FlightPlan; // Recupera l'avió associat a la fila.

                if (plan == null) return; // Surt si la fila no té cap avió associat.

                double velocidad;

                if (double.TryParse( // Intenta convertir el contingut de la cel·la a un nombre decimal.
                    Convert.ToString(fila.Cells["colVel"].Value),
                    out velocidad))
                {
                    if (checker.check_vel(velocidad) == "0") // Continua només si el validador accepta la velocitat.
                    {
                        // Actualizamos la velocidad del avión
                        plan.SetVelocidad(velocidad); // Aplica la velocitat introduïda a l'avió.

                        // Actualizamos el valor visual
                        fila.Cells["colVel"].Value = velocidad.ToString("0"); // Mostra el valor validat a la cel·la.

                        // Comprobamos nuevamente los conflictos
                        ActualizarConflictosGrid(); // Recalcula i redibuixa els conflictes després del canvi.
                    }
                    else
                    {
                        MessageBox.Show("La velocidad introducida no es válida."); // Informa que la velocitat no supera la validació.

                        fila.Cells["colVel"].Value = // Restaura a la cel·la l'última velocitat vàlida.
                            plan.GetVelocidad().ToString("0");
                    }
                }
                else
                {
                    MessageBox.Show("Introduce una velocidad numérica."); // Informa que cal introduir un valor numèric.

                    fila.Cells["colVel"].Value = // Restaura a la cel·la l'última velocitat vàlida.
                        plan.GetVelocidad().ToString("0");
                }
            }
        }

        // Recalcula els conflictes i actualitza els colors de les files i el radar.
        private void ActualizarConflictosGrid()
        {
            List<FlightPlan> conflictos = // Obté els conflictes actuals per actualitzar els colors de la graella.
                conflictDetector.ConflictosDetectados();

            foreach (DataGridViewRow fila in Frm_DataGrid.Rows) // Recorre totes les files de vols per aplicar-ne l'estat visual.
            {
                FlightPlan plan = fila.Tag as FlightPlan; // Recupera l'avió associat a la fila.

                if (plan == null) continue; // Salta les files que no representen cap avió.

                if (conflictos.Contains(plan)) // Aplica l'estil d'alerta als avions que tenen conflicte.
                {
                    fila.DefaultCellStyle.BackColor = Color.Red; // Pinta de vermell el fons de la fila conflictiva.
                    fila.DefaultCellStyle.ForeColor = Color.White; // Mostra el text en blanc sobre el fons vermell.
                }
                else // Restaura els colors habituals quan l'avió no té conflictes.
                {
                    fila.DefaultCellStyle.BackColor = Color.FromArgb(10, 20, 40); // Aplica el color normal de fons.
                    fila.DefaultCellStyle.ForeColor = Color.Orange; // Aplica el color normal del text.
                }
            }
            Frm_Radar_Panel.Invalidate(); // Redibuixa el radar perquè reflecteixi l'estat actual dels conflictes.
        }

        // Exporta a un fitxer de text els plans de vol disponibles.
        private void Frm_S_Download_Button_Click(object sender, EventArgs e)
        {
            // Se juntan los vuelos de planList en una lista
            List<FlightPlan> lista = new List<FlightPlan>();
            for (int i = 0; i < 10; i++) // Recorre els espais disponibles per recopilar els plans de vol.
            {
                FlightPlan p = planList.GetFlightPlan(i); // Recupera el pla de vol de la posició actual.
                if (p != null) lista.Add(p); // Afegeix a la llista els plans que existeixen.
            }

            if (lista.Count == 0) // Comprova si hi ha vols abans d'obrir el selector per desar.
            {
                av = new _03_Avisos("No hay vuelos que guardar.", conflicto, vuelosEnConflicto, dSeg); // Prepara un avís si no hi ha dades.
                av.ShowDialog(this); // Informa l'usuari que no hi ha vols per desar.
                return; // Surt perquè no hi ha res a escriure.
            }

            // Obre el selector per triar on desar els vols i el tanca en acabar.
            using (SaveFileDialog selector = new SaveFileDialog())
            {
                selector.Title = "Guardar vuelos";
                selector.Filter = "Ficheros de texto (*.txt)|*.txt";
                selector.FileName = "vuelos.txt";
                selector.DefaultExt = "txt";

                if (selector.ShowDialog() != DialogResult.OK) return; // Surt si l'usuari cancel·la el desament.

                // Gestiona els possibles errors d'escriptura del fitxer.
                try
                {
                    reader.GuardarVuelos(selector.FileName, lista); // Desa els plans de vol al fitxer seleccionat.
                    av = new _03_Avisos("Vuelos guardados: " + lista.Count, conflicto, vuelosEnConflicto, dSeg); // Prepara la confirmació amb el nombre de vols.
                }
                catch (IOException)
                {
                    av = new _03_Avisos("No se pudo escribir el fichero (¿está abierto en otro programa?).", conflicto, vuelosEnConflicto, dSeg); // Informa d'un error en escriure el fitxer.
                }
                catch (UnauthorizedAccessException)
                {
                    av = new _03_Avisos("No tienes permiso para guardar en esa carpeta.", conflicto, vuelosEnConflicto, dSeg); // Informa que no hi ha permisos per desar a la carpeta.
                }
                av.ShowDialog(this); // Mostra el resultat del desament o l'error detectat.
            }
        }
    }
}
