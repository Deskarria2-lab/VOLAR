using FlightLib.Base_de_Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;
using FlightLib.Base_de_Datos;

namespace GUI_VOLAR
{
    public partial class FrmLogin : Form
    {
        bool _pantallaCompleta;
        int cont;
        DataBase database;
        UserRepository repository;

        public FrmLogin()
        {
            InitializeComponent();
            database = new DataBase();
            database.Iniciar();
            repository = new UserRepository(database);
            AlternarPantallaCompleta();
            cont = 0;
            TextBoxCorreo.Text = "Usuario";
            TextBoxContraseña.Text = "Contraseña";
            IniciarSesionBut.Text = "Iniciar Sesion";
        }

        private void FrmExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmMW_Click(object sender, EventArgs e)
        {
            AlternarPantallaCompleta();
        }

        private void AlternarPantallaCompleta()
        {
            if (!_pantallaCompleta)
            {
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                Bounds = Screen.FromControl(this).Bounds;

                FrmMW.Image = Properties.Resources.icono_salir_pantalla_completa;
            }
            else
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                this.ControlBox = false;
                WindowState = FormWindowState.Normal;

                FrmMW.Image = Properties.Resources.icono_pantalla_completa;
            }

            _pantallaCompleta = !_pantallaCompleta;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string email = TextBoxCorreo.Text;
            string password = TextBoxContraseña.Text;

            if (cont == 0)
            {

                // Busquem l'usuari a la base de dades
                User user = repository.GetByEmail(email);

                // Comprovem si existeix el correu
                if (user == null)
                {
                    MessageBox.Show("Aquest correu no té cap compte registrat.");
                }
                else
                {
                    // Comprovem si la contrasenya és correcta
                    if (user.Password != password)
                    {
                        MessageBox.Show("La contrasenya és incorrecta.");
                    }
                    else
                    {
                        // Si tot és correcte, obrim el Dashboard
                        FrmDashboard dashboard = new FrmDashboard(this);
                        dashboard.Show();
                        Hide();
                    }
                }
            }

            if (cont == 1)
            {
                if (email == "" || password == "")
                {
                    MessageBox.Show("Has d'introduir el correu i la contrasenya.");
                }
                else if (repository.GetByEmail(email) != null)
                {
                    MessageBox.Show("Aquest correu ja té un compte.");
                }
                else
                {
                    User nuveoUsuario = new User();

                    nuveoUsuario.Email = email;
                    nuveoUsuario.Username = email;
                    nuveoUsuario.Password = password;

                    nuveoUsuario.Hash = "";
                    nuveoUsuario.Salt = "";

                    repository.AddUsers(nuveoUsuario);

                    MessageBox.Show("Compte creat correctament!");

                    // Tornem a la pantalla d'inici de sessió
                    cont = 0;

                    FrmLabel1.Text = "Correu electrònic";
                    FrmLabel2.Text = "Contrasenya";
                    IniciarSesionBut.Text = "Iniciar sessió";

                    FrmLabel2.Visible = true;
                    TextBoxContraseña.Visible = true;

                    TextBoxCorreo.Clear();
                    TextBoxContraseña.Clear();
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (cont == 0)
            {
                FrmLabel1.Text = "Correo Electronico";
                FrmLabel2.Visible = true;
                TextBoxContraseña.Visible = true;
                IniciarSesionBut.Text = "Crear cuenta";
                cont = 1;
            }
        }
    }
}
