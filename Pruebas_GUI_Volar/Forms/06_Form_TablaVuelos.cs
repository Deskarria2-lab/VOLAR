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
        private readonly MethodChecker checker = new MethodChecker();
        private bool cargandoDatos;

        // =========================================================================
        // 2. CONSTRUCTOR
        // =========================================================================
        public Form_TablaVuelos(IEnumerable<FlightPlan> vuelos)
        {
            InitializeComponent();
            this.vuelos = new List<FlightPlan>(vuelos ?? new List<FlightPlan>());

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
                FlightPlan seleccionat = dataGridView1.Rows[e.RowIndex].Tag as FlightPlan;
                FlightPlan altre = vuelos.Find(v => v != seleccionat);

                // Si tenim tots dos vols, calculem la distància 
                if (seleccionat != null && altre != null)
                {
                    double distancia = seleccionat.GetcurrentPosition().Distancia(altre.GetcurrentPosition());

                    string missatge = string.Format(
                        "Vuelo seleccionado: {0}\n" +
                        "Otro vuelo: {1}\n\n" +
                        "Distancia actual entre ambos: {2:F2} unidades",
                        seleccionat.Getid(),
                        altre.Getid(),
                        distancia
                    );

                    // Popup
                    MessageBox.Show(missatge, "Distancia entre vuelos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Se necesitan dos vuelos para calcular la distancia.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

                    vuelo.SetVelocidad(nuevaVelocidad);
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