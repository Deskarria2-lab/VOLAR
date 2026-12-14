using FlightLib;
using FlightLib.Base_de_Datos;
using Pruebas_GUI_Volar.Forms;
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
    public partial class _03_Espacio_Aereo : Form
    {
        Options menu;
        _05_Datos_Avion da;
        bool conflictoDetectado = false;
        private readonly List<FlightPlan> volsCarregats = new List<FlightPlan>();
        DataBase database;
        FlightPlanRepository repository;
        string emailUsuarioActual;
        FlightPlanHistory historial;
        bool historialIniciado = false;

        // CAMBIO: ya no hacen falta el campo "plane" ni la imagen "avion_40":
        // el RadarPanel dibuja el avión él solo.

        // Inicialitza la pantalla, els serveis de dades i els esdeveniments de simulació.
        public _03_Espacio_Aereo(Options menu)
        {
            InitializeComponent();
            this.menu = menu;
            emailUsuarioActual = menu.EmailUsuarioActual; // Conserva la identidad autenticada para limitar las operaciones SQL a su cuenta.

            // Inicialitzem la connexió amb la base de dades i el repositori.
            database = new DataBase();
            repository = new FlightPlanRepository(database);

            // Creem l'objecte que gestionarà l'historial de la simulació.
            historial = new FlightPlanHistory();

            // Connectem amb el mètode automàtic.
            simulacionTimer.Tick += SimulacionTimer_Tick;

            // Connectem els botons amb els mètodes.
            IniciarAutoSim.Click += InicarAutoSim_Click;
            DetenerAutoSim.Click += DetenerAutoSim_Click;

            // CAMBIO: se elimina "EspAereo.Paint += EspAereo_Paint". El RadarPanel se pinta solo.
            // Solo hay que decirle la distancia de seguridad y escuchar cuándo se pulsa un avión.
            EspAereo.DistanciaSeguridad = menu.dSeg;
            //EspAereo.VueloSeleccionado += EspAereo_VueloSeleccionado;
        }

        // Carrega els plans de vol a la pantalla i inicia l'historial de la simulació.
        private void LoadBut_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < 10; i++)
            {
                FlightPlan plan = menu.planList.GetFlightPlan(i);

                if (plan != null && !volsCarregats.Contains(plan))
                {
                    plan.Restart();
                    volsCarregats.Add(plan);
                }
            }

            // Inicialitzem l'historial amb les posicions inicials dels avions.
            historial.Iniciar(menu.planList);
            historialIniciado = true;

            // CAMBIO: se pasan al radar los vuelos cargados y la distancia de seguridad actual.
            EspAereo.DistanciaSeguridad = menu.dSeg;
            SincronizarRadar();
            RefrescarRadar();
            detectarConflicto(sender, e);
        }

        // Avança un cicle de simulació i comprova arribades i conflictes.
        private void CicloBut_Click(object sender, EventArgs e)
        {
            foreach (FlightPlan plan in volsCarregats)
            {
                plan.Mover(menu.tCicl);
            }

            historial.RegistrarPas(menu.planList);     // Guardem el nou estat després del moviment.
            RefrescarRadar();                          // CAMBIO: antes EspAereo.Invalidate()
            ComprovarDestino();
            ComprovarConflictes();
        }

        // Executa automàticament cada 500 ms.
        private void SimulacionTimer_Tick(object sender, EventArgs e)
        {
            // Recorrem les 10 posicions possibles de la llista de plans de vol.
            for (int i = 0; i < 10; i++)
            {
                // Comprovem que hi hagi un pla de vol
                if (menu.planList.GetFlightPlan(i) != null)
                {
                    // Movem l'avió segons el temps de cicle establert.
                    menu.planList.GetFlightPlan(i).Mover(menu.tCicl);
                }
            }

            historial.RegistrarPas(menu.planList);     // Guardem el nou estat després del moviment.
            // Actualitzem el dibuix per mostrar les noves posicions dels avions.
            RefrescarRadar();                          // CAMBIO: antes EspAereo.Invalidate()
            ComprovarConflictes();
            ComprovarDestino();
        }

        //Inicia la simulació automàtica quan premem el botó
        private void InicarAutoSim_Click(object sender, EventArgs e)
        {
            // Posem en marxa el temporitzador.
            simulacionTimer.Start();
        }

        //Atura la simulació automàtica quan premem el botó
        private void DetenerAutoSim_Click(object sender, EventArgs e)
        {
            simulacionTimer.Stop();
        }

        // CAMBIO: el método EspAereo_Paint desaparece. Dibujar aviones, rutas y zonas de
        // conflicto ahora lo hace el propio RadarPanel (en su OnPaint).

        // Detecta conflictes entre avions i mostra el formulari de resolució
        // Utilitzem un contador per assegurar-nos que només es mostra un formulari de conflicte una vegada

        int ComprovarConflictes_Cont = 0;
        private void ComprovarConflictes()
        {

            for (int i = 0; i < 10; i++) // Recorrem les 10 posicions possibles de la llista de plans de vol (anirem comparant cada avió amb els seguents de la llista)
            {
                FlightPlan avio1 = menu.planList.GetFlightPlan(i);

                if (avio1 != null)
                {
                    for (int j = i + 1; j < 10; j++)
                    {
                        FlightPlan avio2 = menu.planList.GetFlightPlan(j);

                        if (avio2 != null)
                        {
                            if (ComprovarConflictes_Cont == 0 && avio1.Conflicto(avio2, menu.dSeg)) // Utilitzem el metode Conflicto de la classe FlightPlan (Fase 1)
                            {
                                simulacionTimer.Stop();
                                conflictoDetectado = true;
                                ComprovarConflictes_Cont = 1;
                                string avions = avio1.Getid() + " - " + avio2.Getid();
                                finestraConflictes finestra = new finestraConflictes(menu.planList, menu.dSeg, avions, menu.CambiosVelocidad); // Comparte el registro para guardar cada cambio automático.
                                finestra.ShowDialog();
                                RefrescarRadar();      // CAMBIO: antes EspAereo.Invalidate()
                                return;
                            }
                        }
                    }
                }
            }
        }


        // Obre la taula amb tots els plans de vol configurats.
        private void DataGridBut_Click(object sender, EventArgs e)
        {
            List<FlightPlan> vuelos = new List<FlightPlan>();
            for (int i = 0; i < menu.planList.GetNPlanes(); i++)
            {
                vuelos.Add(menu.planList.GetFlightPlan(i));
            }

            Form_TablaVuelos ventanaTabla = new Form_TablaVuelos(vuelos, menu.CambiosVelocidad); // Comparte el registro para conservar y consultar los cambios manuales.
            ventanaTabla.ShowDialog();
            RefrescarRadar();                  // CAMBIO: antes EspAereo.Invalidate()
        }

        // Detecta els conflictes actuals i, si n'hi ha, n'obre el formulari.
        private void detectarConflicto(object sender, EventArgs e)
        {

            // Creem l'objecte detector passant-li la llista i la distància de seguretat
            ConflictDetector detector = new ConflictDetector(menu.planList, menu.dSeg);

            // Cridem al mètode ConflictosDetectados(), que retorna una llista de plans de vol
            List<FlightPlan> llistaConfliges = detector.ConflictosDetectados();

            // Comprovem si la llista té elements (si conté algun conflicte)
            if (llistaConfliges.Count > 0)
            {
                string avions = string.Join(", ", llistaConfliges.Select(avio => avio.Getid()));
                finestraConflictes finestraConflictes = new finestraConflictes(menu.planList, menu.dSeg, avions, menu.CambiosVelocidad); // Comparte el registro para guardar cada cambio automático.
                finestraConflictes.ShowDialog();
                RefrescarRadar();              // CAMBIO: las velocidades pueden haber cambiado en la ventana
            }
        }

        // Comprova si tots els avions han arribat i atura la simulació.
        private void ComprovarDestino()
        {
            int totalAvions = 0;
            int avionsArribats = 0;

            for (int i = 0; i < 10; i++)
            {
                FlightPlan avio = menu.planList.GetFlightPlan(i);
                if (avio != null)
                {
                    totalAvions++;

                    // Obtenim les coordenades actuals i finals
                    double xActual = avio.GetcurrentPosition().GetX();
                    double yActual = avio.GetcurrentPosition().GetY();
                    double xFinal = avio.GetfinalPosition().GetX();
                    double yFinal = avio.GetfinalPosition().GetY();

                    if (xActual == xFinal && yActual == yFinal)
                    {
                        avionsArribats++;
                    }
                }
            }

            if (avionsArribats == totalAvions)
            {
                simulacionTimer.Stop();
                MessageBox.Show("Tots els avions han arribat a la seva destinació");
            }
        }

        private void DetenerAutoSim_Click_1(object sender, EventArgs e)
        {

        }

        private void Restartbut_Click(object sender, EventArgs e)
        {

        }

        // Reinicia la simulació a les posicions inicials i conserva la velocitat actual de cada avió.
        private void Restartbut_Click_1(object sender, EventArgs e)
        {
            simulacionTimer.Stop();
            conflictoDetectado = false;
            ComprovarConflictes_Cont = 0;

            foreach (FlightPlan plan in volsCarregats) // Recorre els avions carregats per reiniciar-ne les posicions.
            {
                plan.Restart(); // Retorna l'avió a la posició inicial sense modificar-ne la velocitat actual.

            }

            // Reiniciem també l'historial
            historial.Iniciar(menu.planList);
            historialIniciado = true;

            EspAereo.DistanciaSeguridad = menu.dSeg;
            RefrescarRadar();                  // CAMBIO: antes EspAereo.Invalidate()
            detectarConflicto(sender, e);
        }

        // Simplement et mostra un missatge amb instruccions per canviar la velocitat d'un avió 
        private void CanviVelocitat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Canvia la velocitat de l'avió clicant i introduint un nou valor a la casella de velocitat");
            DataGridBut_Click(sender, e);
        }

        // Desa a la base de dades l'historial de la simulació de l'usuari.
        private void GuardarSimulación_Click(object sender, EventArgs e)
        {
            bool conexionIniciada = false;

            try
            {
                if (string.IsNullOrWhiteSpace(emailUsuarioActual))
                {
                    MessageBox.Show("No s'ha identificat l'usuari actual.");
                    return;
                }

                if (!historialIniciado || historial.Count == 0 || menu.planList == null || menu.planList.GetNPlanes() == 0)
                {
                    MessageBox.Show("No hi ha cap simulació amb avions per guardar.");
                    return;
                }

                historial.RegistrarPas(menu.planList); // Captura posicions, velocitats i dades editades en el moment de prémer Guardar.

                database.Iniciar();
                conexionIniciada = true;

                // Ens assegurem que la taula existeix.
                repository.CrearTabla();

                // Obtenim tots els estats de l'Stack en ordre cronològic.
                List<List<FlightPlanData>> estados =
                    historial.ObtenerEstadosPerGuardar();

                // Guardem l'historial complet de l'usuari.
                repository.GuardarHistorial(emailUsuarioActual, estados, menu.dSeg, menu.tCicl, menu.CambiosVelocidad); // Guarda simulación, parámetros y cambios para este usuario.

                MessageBox.Show("La simulació s'ha guardat correctament.");
            }
            catch (Exception ex)
            {
                // CAMBIO: se muestra el motivo del error (y desaparece el aviso CS0168 de "ex" sin usar)
                MessageBox.Show("Error en guardar la simulació: " + ex.Message);
            }
            finally
            {
                if (conexionIniciada)
                {
                    database.Cerrar();
                }
            }
        }

        private void CargarSimulacion_Click(object sender, EventArgs e) // Restaura la darrera simulació guardada per l'usuari autenticat.
        {
            bool conexionIniciada = false; // Indica si el mètode ha obert la connexió que haurà de tancar.

            try // Captura errors de la base de dades o de reconstrucció de la simulació.
            {
                if (string.IsNullOrWhiteSpace(emailUsuarioActual)) // Comprova que hi hagi una identitat autenticada.
                {
                    MessageBox.Show("No s'ha identificat l'usuari actual."); // Informa si la pantalla no té propietari de sessió.
                    return; // Atura la càrrega sense una identitat de propietari.
                }

                simulacionTimer.Stop(); // Atura qualsevol avanç automàtic abans de substituir l'estat actual.
                database.Iniciar(); // Obre el fitxer SQLite persistent de l'aplicació.
                conexionIniciada = true; // Registra que la connexió s'ha obert correctament.
                repository.CrearTabla(); // Crea o migra les taules abans de consultar simulacions guardades.

                List<List<FlightPlanData>> estados = repository.CargarHistorial(emailUsuarioActual); // Recupera només l'historial associat al compte autenticat.
                if (estados.Count == 0 || estados[estados.Count - 1] == null || estados[estados.Count - 1].Count == 0) // Comprova que hi hagi un estat amb avions.
                {
                    MessageBox.Show("No hi ha cap simulació guardada per a aquest usuari."); // Informa que aquest compte encara no té cap còpia.
                    return; // Manté intactes els avions que ja hi hagués carregats.
                }
                List<FlightSpeedChangeData> cambiosVelocidadGuardados = repository.CargarCambiosVelocidad(emailUsuarioActual); // Recupera els canvis de velocitat de la mateixa compte.

                double distanciaSeguridad; // Reserva el valor de seguretat que es llegirà de SQLite.
                double tiempoCiclo; // Reserva el temps de cicle que es llegirà de SQLite.
                repository.CargarConfiguracion(emailUsuarioActual, out distanciaSeguridad, out tiempoCiclo); // Recupera la configuració propietat del mateix usuari.

                FlightPlanList planesRestaurados = historial.ReconstruirPlanes(estados[estados.Count - 1]); // Reconstrueix els avions a partir de l'estat més recent.
                if (planesRestaurados.GetNPlanes() == 0) // Comprova que l'estat reconstruït contingui avions vàlids.
                {
                    MessageBox.Show("La simulació guardada no conté cap avió vàlid."); // Informa que no es pot reconstruir l'estat desat.
                    return; // Evita substituir la simulació actual per una llista buida.
                }

                menu.planList = planesRestaurados; // Substitueix els plans actuals pels plans restaurats.
                menu.CambiosVelocidad.Clear(); // Elimina els canvis de la simulació anterior abans de carregar els guardats.
                menu.CambiosVelocidad.AddRange(cambiosVelocidadGuardados); // Restaura els canvis de velocitat de l'usuari autenticat.
                menu.dSeg = distanciaSeguridad; // Restaura la distància de seguretat de la simulació.
                menu.tCicl = tiempoCiclo; // Restaura el temps de cicle de la simulació.
                volsCarregats.Clear(); // Elimina les referències als avions de la simulació anterior.
                for (int i = 0; i < menu.planList.GetNPlanes(); i++) // Recorre els avions reconstruïts.
                {
                    FlightPlan plan = menu.planList.GetFlightPlan(i); // Obté l'avió de la posició actual de la llista.
                    if (plan != null) volsCarregats.Add(plan); // Afegeix l'avió vàlid a la col·lecció del formulari.
                }

                historial.CargarHistorial(estados); // Restaura tots els passos per permetre continuar i retrocedir.
                historialIniciado = true; // Marca que hi ha un historial operatiu després de carregar-lo.
                conflictoDetectado = false; // Reinicia l'estat de detecció de conflictes per a la simulació restaurada.
                ComprovarConflictes_Cont = 0; // Permet tornar a mostrar un avís de conflicte si cal.
                EspAereo.Seleccionado = null; // Evita mantenir seleccionat un objecte de la simulació anterior.
                EspAereo.DistanciaSeguridad = menu.dSeg; // Actualitza la distància de seguretat dibuixada pel radar.
                SincronizarRadar(); // Publica la llista restaurada al control del radar.
                RefrescarRadar(); // Redibuixa els avions i els conflictes amb les dades restaurades.
                MessageBox.Show("La simulació s'ha carregat correctament."); // Confirma que s'ha recuperat l'estat desat.
            }
            catch (Exception ex) // Captura i mostra errors sense tancar l'aplicació.
            {
                MessageBox.Show("No s'ha pogut carregar la simulació: " + ex.Message); // Explica el motiu pel qual la càrrega ha fallat.
            }
            finally // Tanca la connexió també quan hi ha una sortida anticipada o una excepció.
            {
                if (conexionIniciada) database.Cerrar(); // Allibera SQLite només si aquesta acció l'ha obert.
            }
        }

        private void MostrarCambiosVelocidadBut_Click(object sender, EventArgs e) // Mostra tots els canvis de velocitat registrats a la sessió.
        {
            if (menu.CambiosVelocidad.Count == 0) // Comprueba si todavía no se ha registrado ningún cambio de velocidad.
            {
                MessageBox.Show("No hay cambios de velocidad registrados.", "Historial de cambios", MessageBoxButtons.OK, MessageBoxIcon.Information); // Informa si el historial está vacío.
                return; // Evita abrir un resumen sin registros.
            }

            StringBuilder mensaje = new StringBuilder("Historial de cambios de velocidad:"); // Inicia el resumen que contendrá todos los cambios.
            for (int i = 0; i < menu.CambiosVelocidad.Count; i++) // Recorre los cambios en el orden en que ocurrieron.
            {
                mensaje.AppendLine(); // Separa cada entrada del cambio anterior.
                mensaje.AppendLine(string.Format("Cambio {0}", i + 1)); // Numera el cambio dentro del historial.
                mensaje.AppendLine(menu.CambiosVelocidad[i].ToDisplayString()); // Añade ID, velocidades y datos de compañía.
            }

            MessageBox.Show(mensaje.ToString(), "Todos los cambios de velocidad", MessageBoxButtons.OK, MessageBoxIcon.Information); // Presenta el historial completo en un solo popup.
        }

        // Recupera el pas anterior de l'historial i actualitza la pantalla
        private void Retrocedir_Click(object sender, EventArgs e)
        {
            // Aturem la simulació automàtica
            simulacionTimer.Stop();

            // Comprovem que hi hagi historial
            if (!historialIniciado || historial.Count <= 1)
            {
                MessageBox.Show("No hi ha cap pas anterior.");
                return;
            }

            // CAMBIO: DesferPas crea aviones NUEVOS, así que el radar perdería el avión seleccionado.
            // Guardamos su ID para volver a seleccionarlo después.
            string idSeleccionat = EspAereo.Seleccionado != null ? EspAereo.Seleccionado.Getid() : null;

            // Recuperem l'estat anterior
            FlightPlanList estatAnterior = historial.DesferPas();

            if (estatAnterior == null)
            {
                MessageBox.Show("No s'ha pogut recuperar l'estat anterior.");
                return;
            }

            // Actualitzem la llista principal de plans
            menu.planList = estatAnterior;

            // Actualitzem la llista d'avions que es dibuixen
            volsCarregats.Clear();

            for (int i = 0; i < menu.planList.GetNPlanes(); i++)
            {
                FlightPlan avio = menu.planList.GetFlightPlan(i);

                if (avio != null)
                {
                    volsCarregats.Add(avio);
                }
            }

            // CAMBIO: se pasan al radar los aviones nuevos y se recupera la selección por ID
            SincronizarRadar();
            EspAereo.Seleccionado = volsCarregats.FirstOrDefault(v => v.Getid() == idSeleccionat);
            RefrescarRadar();
        }

        // ---------------------------------------------------------------------------------
        // MÉTODOS NUEVOS para trabajar con el RadarPanel
        // ---------------------------------------------------------------------------------

        // El radar guarda su propia lista (EspAereo.Vuelos): hay que copiarle los vuelos cargados.
        void SincronizarRadar()
        {
            EspAereo.Vuelos.Clear();
            EspAereo.Vuelos.AddRange(volsCarregats);
        }

        // Calcula qué aviones están en conflicto y repinta el radar.
        // Sustituye a lo que hacía antes EspAereo_Paint con plan.Conflicto(altreAvio, dSeg).
        void RefrescarRadar()
        {
            ConflictDetector detector = new ConflictDetector(menu.planList, menu.dSeg);
            EspAereo.MarcarConflictos(detector.ConflictosDetectados());   // repinta el radar
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}