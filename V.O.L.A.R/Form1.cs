using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace V.O.L.A.R
{
    public partial class Form1 : Form
    {
        private Button currentButton;
        private Form activeForm;
        public Form1()
        {
            InitializeComponent();
        }
        private void OpenChildForm(Form childForm, object btnSender) 
        {
            if (activeForm != null) 
            {
                activeForm.Close();
            }
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.Panel_Desktop.Controls.Add(childForm);
            this.Panel_Desktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            Label_FormTitle.Text = childForm.Text;
        }

        private void Boton_Dashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Dashboard(), sender);
        }

        private void Boton_Crear_Vuelos_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Plan_de_Vuelo(), sender);
        }
    }
}
