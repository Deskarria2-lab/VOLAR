using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using FlightLib;
using FlightLib.Base_de_Datos;

namespace Pruebas_GUI_Volar.Forms
{
    public partial class Form_TablaVuelos : Form
    {
        // =========================================================================
        // 1. ATRIBUTS (Variables de la classe)
        // =========================================================================
        private readonly List<FlightPlan> vuelos;
        private readonly List<FlightSpeedChangeData> cambiosVelocidad; // Comparte el registro de la sesión con el formulario principal.
        private readonly MethodChecker checker = new MethodChecker();
        private bool cargandoDatos;

        // =========================================================================
        // 2. CONSTRUCTOR
        // =========================================================================
        public Form_TablaVuelos(IEnumerable<FlightPlan> vuelos, List<FlightSpeedChangeData> cambiosVelocidad) // Recibe los vuelos y el registro compartido de cambios.
        {
            InitializeComponent();
            this.vuelos = new List<FlightPlan>(vuelos ?? new List<FlightPlan>());
            this.cambiosVelocidad = cambiosVelocidad ?? new List<FlightSpeedChangeData>(); // Garantiza que los cambios manuales se puedan registrar.

            CargarDatosEnTabla();
            dataGridView1.CellClick += DataGridView1_CellClick;
            dataGridView1.CellValueChanged += DataGridView1_CellValueChanged;
            dataGridView1.CurrentCellDirtyStateChanged += DataGridView1_CurrentCellDirtyStateChanged;
        }

       
        private void Form_TablaVuelos_Load(object sender, EventArgs e)
        {
        }
        

        // =========================================================================
        // 3. MÈTODE PER CARREGAR LES DADES A LA TAULA
        // =========================================================================
        private void CargarDatosEnTabla()
        {
            //Configurem la taula 
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

      
            dataGridView1.Columns.Add("ID", "Identificador");
            dataGridView1.Columns.Add("PosActual", "Posición Actual");
            dataGridView1.Columns.Add("PosFinal", "Posición Final");
            dataGridView1.Columns.Add("Velocidad", "Velocidad");
            dataGridView1.Columns.Add("CompanyName", "Compañía");
            dataGridView1.Columns.Add("CompanyTelephone", "Teléfono");
            dataGridView1.Columns.Add("CompanyEmail", "Email");
            dataGridView1.Columns["ID"].ReadOnly = true;
            dataGridView1.Columns["PosActual"].ReadOnly = true;
            dataGridView1.Columns["PosFinal"].ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            cargandoDatos = true;
            foreach (FlightPlan vuelo in vuelos)
            {
                Position posActual = vuelo.GetcurrentPosition();
                Position posFinal = vuelo.GetfinalPosition();
                int rowIndex = dataGridView1.Rows.Add(
                    vuelo.Getid(),
                    "(" + posActual.GetX().ToString("F2") + ", " + posActual.GetY().ToString("F2") + ")",
                    "(" + posFinal.GetX().ToString("F2") + ", " + posFinal.GetY().ToString("F2") + ")",
                    vuelo.GetVelocidad().ToString("F2"),
                    vuelo.GetCompanyName(),
                    vuelo.GetCompanyTelephone(),
                    vuelo.GetCompanyEmail());
                dataGridView1.Rows[rowIndex].Tag = vuelo;
            }

            cargandoDatos = false;
        }
        // =========================================================================
        // 4. FUNCIO PER ENSENYAR DISTANCIA ENTRE VOLS
        // =========================================================================
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Comprovem que s'ha clicat una fila vàlida i no la capçalera
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count &&
                e.ColumnIndex >= 0 && e.ColumnIndex < dataGridView1.Columns.Count)
            {
                if (e.ColumnIndex >= 3) return;
                FlightPlan seleccionat = dataGridView1.Rows[e.RowIndex].Tag as FlightPlan; // Recupera el pla de vol associat a la fila clicada.
                if (seleccionat == null) // Comprova que la fila seleccionada conté un avió.
                {
                    MessageBox.Show("No se ha podido identificar el vuelo seleccionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Avisa si la fila no té cap avió associat.
                    return; // Atura el càlcul quan no hi ha cap avió seleccionat.
                }

                List<string> distancias = new List<string>(); // Emmagatzema una línia amb la distància de cada altre avió.
                foreach (FlightPlan altre in vuelos) // Recorre tots els avions carregats al pla.
                {
                    if (ReferenceEquals(altre, seleccionat)) continue; // Omet l'avió seleccionat perquè no es calculi la distància amb si mateix.

                    double distancia = seleccionat.GetcurrentPosition().Distancia(altre.GetcurrentPosition()); // Calcula la distància entre les posicions actuals dels dos avions.
                    distancias.Add(string.Format("Vuelo {0}: {1:F2} unidades", altre.Getid(), distancia)); // Desa la distància amb l'identificador de l'altre avió.
                }

                if (distancias.Count == 0) // Comprova si no hi ha cap altre avió amb què calcular distàncies.
                {
                    MessageBox.Show("Se necesitan al menos dos vuelos para calcular las distancias.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Informa que cal un altre avió.
                    return; // Atura el procés perquè no hi ha distàncies per mostrar.
                }

                string missatge = string.Format("Vuelo seleccionado: {0}\n\nDistancias actuales respecto a los demás vuelos:\n{1}", seleccionat.Getid(), string.Join(Environment.NewLine, distancias)); // Construeix el missatge amb totes les distàncies calculades.
                MessageBox.Show(missatge, "Distancias entre vuelos", MessageBoxButtons.OK, MessageBoxIcon.Information); // Mostra les distàncies de l'avió seleccionat respecte a tots els altres.
            }
            else
            {
                MessageBox.Show("Fila no válida seleccionada");
            }
        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (cargandoDatos || e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count) return;

            FlightPlan vuelo = dataGridView1.Rows[e.RowIndex].Tag as FlightPlan;
            if (vuelo == null) return;

            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            try
            {
                if (columnName == "Velocidad")
                {
                    double nuevaVelocidad;
                    if (!double.TryParse(Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells[columnName].Value),
                        NumberStyles.Float, CultureInfo.CurrentCulture, out nuevaVelocidad) ||
                        checker.check_vel(nuevaVelocidad) != "0")
                    {
                        MessageBox.Show("La velocidad introducida no es válida.");
                        CargarDatosEnTabla();
                        return;
                    }

                    double velocidadAnterior = vuelo.GetVelocidad(); // Conserva la velocidad antes de aplicar la edición manual.
                    if (velocidadAnterior == nuevaVelocidad) return; // Ignora entradas que no cambian el valor real.
                    vuelo.SetVelocidad(nuevaVelocidad); // Aplica la velocidad introducida por el usuario.
                    FlightSpeedChangeData cambio = new FlightSpeedChangeData // Construye el detalle completo del cambio manual.
                    {
                        FlightId = vuelo.Getid(), // Conserva el ID del avión editado.
                        OldSpeed = velocidadAnterior, // Conserva la velocidad anterior a la edición.
                        NewSpeed = nuevaVelocidad, // Conserva la velocidad introducida.
                        CompanyName = vuelo.GetCompanyName(), // Conserva el nombre actual de la compañía.
                        CompanyTelephone = vuelo.GetCompanyTelephone(), // Conserva el teléfono actual de la compañía.
                        CompanyEmail = vuelo.GetCompanyEmail() // Conserva el correo actual de la compañía.
                    };
                    cambiosVelocidad.Add(cambio); // Añade el cambio al historial compartido de la sesión.
                    MessageBox.Show(cambio.ToDisplayString(), "Cambio de velocidad", MessageBoxButtons.OK, MessageBoxIcon.Information); // Muestra un popup por este cambio manual.
                    return;
                }

                if (columnName == "CompanyName" || columnName == "CompanyTelephone" || columnName == "CompanyEmail")
                {
                    string name = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["CompanyName"].Value).Trim();
                    string telephone = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["CompanyTelephone"].Value).Trim();
                    string email = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["CompanyEmail"].Value).Trim();

                    string validationError = string.IsNullOrWhiteSpace(name)
                        ? "Cal indicar el nom de la companyia."
                        : checker.check_telephone(telephone);
                    if (validationError == "0") validationError = checker.check_email(email);

                    if (validationError != "0")
                    {
                        MessageBox.Show(validationError);
                        CargarDatosEnTabla();
                        return;
                    }

                    new FlightCompanyRepository().AddOrUpdateCompany(new FlightCompanies
                    {
                        Name = name,
                        Telephone = telephone,
                        Email = email
                    });
                    vuelo.SetCompanyName(name);
                    vuelo.SetCompanyTelephone(telephone);
                    vuelo.SetCompanyEmail(email);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No s'ha pogut desar el canvi: " + ex.Message);
                CargarDatosEnTabla();
            }
        }

        private void DataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}