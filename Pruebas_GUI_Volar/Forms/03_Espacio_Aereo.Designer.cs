namespace Pruebas_GUI_Volar
{
    partial class _03_Espacio_Aereo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.CicloBut = new System.Windows.Forms.Button();
            this.LoadBut = new System.Windows.Forms.Button();
            this.simulacionTimer = new System.Windows.Forms.Timer(this.components);
            this.IniciarAutoSim = new System.Windows.Forms.Button();
            this.DetenerAutoSim = new System.Windows.Forms.Button();
            this.DataGridBut = new System.Windows.Forms.Button();
            this.Restartbut = new System.Windows.Forms.Button();
            this.CanviVelocitat = new System.Windows.Forms.Button();
            this.GuardarSimulación = new System.Windows.Forms.Button();
            this.Retrocedir = new System.Windows.Forms.Button();
            this.CargarSimulacion = new System.Windows.Forms.Button();
            this.MostrarCambiosVelocidadBut = new System.Windows.Forms.Button();
            this.EspAereo = new Pruebas_GUI_Volar.RadarPanel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.label1.Location = new System.Drawing.Point(497, 150);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 45);
            this.label1.TabIndex = 2;
            this.label1.Text = "0";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.label2.Location = new System.Drawing.Point(490, 1194);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 45);
            this.label2.TabIndex = 3;
            this.label2.Text = "599";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(588, 48);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 32);
            this.label3.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1652, 48);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 32);
            this.label4.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.label5.Location = new System.Drawing.Point(550, 90);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 45);
            this.label5.TabIndex = 6;
            this.label5.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.label6.Location = new System.Drawing.Point(1285, 90);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 45);
            this.label6.TabIndex = 7;
            this.label6.Text = "599";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.label7.Location = new System.Drawing.Point(699, 25);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(435, 72);
            this.label7.TabIndex = 8;
            this.label7.Text = "ESPACIO AÉREO";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.label8.Location = new System.Drawing.Point(62, 48);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(262, 65);
            this.label8.TabIndex = 9;
            this.label8.Text = "ACCIONES";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CicloBut
            // 
            this.CicloBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.CicloBut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.CicloBut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CicloBut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.CicloBut.Location = new System.Drawing.Point(56, 255);
            this.CicloBut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CicloBut.Name = "CicloBut";
            this.CicloBut.Size = new System.Drawing.Size(126, 49);
            this.CicloBut.TabIndex = 11;
            this.CicloBut.Text = "▶  Ejecutar ciclo";
            this.CicloBut.UseVisualStyleBackColor = false;
            this.CicloBut.Click += new System.EventHandler(this.CicloBut_Click);
            // 
            // LoadBut
            // 
            this.LoadBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.LoadBut.FlatAppearance.BorderSize = 0;
            this.LoadBut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LoadBut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(20)))), ((int)(((byte)(40)))));
            this.LoadBut.Location = new System.Drawing.Point(56, 138);
            this.LoadBut.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.LoadBut.Name = "LoadBut";
            this.LoadBut.Size = new System.Drawing.Size(236, 49);
            this.LoadBut.TabIndex = 13;
            this.LoadBut.Text = "↓  Cargar datos de vuelos";
            this.LoadBut.UseVisualStyleBackColor = false;
            this.LoadBut.Click += new System.EventHandler(this.LoadBut_Click);
            // 
            // simulacionTimer
            // 
            this.simulacionTimer.Tick += new System.EventHandler(this.SimulacionTimer_Tick);
            // 
            // IniciarAutoSim
            // 
            this.IniciarAutoSim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.IniciarAutoSim.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.IniciarAutoSim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.IniciarAutoSim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.IniciarAutoSim.Location = new System.Drawing.Point(56, 312);
            this.IniciarAutoSim.Name = "IniciarAutoSim";
            this.IniciarAutoSim.Size = new System.Drawing.Size(236, 49);
            this.IniciarAutoSim.TabIndex = 15;
            this.IniciarAutoSim.Text = "▶  Iniciar / continuar";
            this.IniciarAutoSim.UseVisualStyleBackColor = false;
            // 
            // DetenerAutoSim
            // 
            this.DetenerAutoSim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(47)))), ((int)(((byte)(62)))));
            this.DetenerAutoSim.FlatAppearance.BorderSize = 0;
            this.DetenerAutoSim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DetenerAutoSim.ForeColor = System.Drawing.Color.White;
            this.DetenerAutoSim.Location = new System.Drawing.Point(56, 368);
            this.DetenerAutoSim.Name = "DetenerAutoSim";
            this.DetenerAutoSim.Size = new System.Drawing.Size(200, 49);
            this.DetenerAutoSim.TabIndex = 16;
            this.DetenerAutoSim.Text = "■  Detener simulación";
            this.DetenerAutoSim.UseVisualStyleBackColor = false;
            // 
            // DataGridBut
            // 
            this.DataGridBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.DataGridBut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.DataGridBut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DataGridBut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.DataGridBut.Location = new System.Drawing.Point(56, 425);
            this.DataGridBut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DataGridBut.Name = "DataGridBut";
            this.DataGridBut.Size = new System.Drawing.Size(184, 49);
            this.DataGridBut.TabIndex = 17;
            this.DataGridBut.Text = "▦  Vuelos y distancias";
            this.DataGridBut.UseVisualStyleBackColor = false;
            this.DataGridBut.Click += new System.EventHandler(this.DataGridBut_Click);
            // 
            // Restartbut
            // 
            this.Restartbut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.Restartbut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.Restartbut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Restartbut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.Restartbut.Location = new System.Drawing.Point(56, 197);
            this.Restartbut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Restartbut.Name = "Restartbut";
            this.Restartbut.Size = new System.Drawing.Size(188, 49);
            this.Restartbut.TabIndex = 18;
            this.Restartbut.Text = "↻  Reiniciar simulación";
            this.Restartbut.UseVisualStyleBackColor = false;
            this.Restartbut.Click += new System.EventHandler(this.Restartbut_Click_1);
            // 
            // CanviVelocitat
            // 
            this.CanviVelocitat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.CanviVelocitat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.CanviVelocitat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CanviVelocitat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.CanviVelocitat.Location = new System.Drawing.Point(56, 482);
            this.CanviVelocitat.Name = "CanviVelocitat";
            this.CanviVelocitat.Size = new System.Drawing.Size(184, 49);
            this.CanviVelocitat.TabIndex = 19;
            this.CanviVelocitat.Text = "↕  Cambiar velocidad";
            this.CanviVelocitat.UseVisualStyleBackColor = false;
            this.CanviVelocitat.Click += new System.EventHandler(this.CanviVelocitat_Click);
            // 
            // GuardarSimulación
            // 
            this.GuardarSimulación.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.GuardarSimulación.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.GuardarSimulación.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GuardarSimulación.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.GuardarSimulación.Location = new System.Drawing.Point(56, 537);
            this.GuardarSimulación.Name = "GuardarSimulación";
            this.GuardarSimulación.Size = new System.Drawing.Size(184, 49);
            this.GuardarSimulación.TabIndex = 20;
            this.GuardarSimulación.Text = "⇩  Guardar simulación";
            this.GuardarSimulación.UseVisualStyleBackColor = false;
            this.GuardarSimulación.Click += new System.EventHandler(this.GuardarSimulación_Click);
            // 
            // Retrocedir
            // 
            this.Retrocedir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.Retrocedir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.Retrocedir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Retrocedir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.Retrocedir.Location = new System.Drawing.Point(56, 592);
            this.Retrocedir.Name = "Retrocedir";
            this.Retrocedir.Size = new System.Drawing.Size(184, 49);
            this.Retrocedir.TabIndex = 21;
            this.Retrocedir.Text = "↶  Retroceder";
            this.Retrocedir.UseVisualStyleBackColor = false;
            this.Retrocedir.Click += new System.EventHandler(this.Retrocedir_Click);
            // 
            // CargarSimulacion
            // 
            this.CargarSimulacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.CargarSimulacion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.CargarSimulacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CargarSimulacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.CargarSimulacion.Location = new System.Drawing.Point(56, 647);
            this.CargarSimulacion.Name = "CargarSimulacion";
            this.CargarSimulacion.Size = new System.Drawing.Size(184, 119);
            this.CargarSimulacion.TabIndex = 22;
            this.CargarSimulacion.Text = "⇧  Cargar simulación desde usuario";
            this.CargarSimulacion.UseVisualStyleBackColor = false;
            this.CargarSimulacion.Click += new System.EventHandler(this.CargarSimulacion_Click);
            // 
            // MostrarCambiosVelocidadBut
            // 
            this.MostrarCambiosVelocidadBut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.MostrarCambiosVelocidadBut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(185)))), ((int)(((byte)(245)))));
            this.MostrarCambiosVelocidadBut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MostrarCambiosVelocidadBut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.MostrarCambiosVelocidadBut.Location = new System.Drawing.Point(56, 775);
            this.MostrarCambiosVelocidadBut.Name = "MostrarCambiosVelocidadBut";
            this.MostrarCambiosVelocidadBut.Size = new System.Drawing.Size(184, 49);
            this.MostrarCambiosVelocidadBut.TabIndex = 24;
            this.MostrarCambiosVelocidadBut.Text = "☷  Ver todos los cambios";
            this.MostrarCambiosVelocidadBut.UseVisualStyleBackColor = false;
            this.MostrarCambiosVelocidadBut.Click += new System.EventHandler(this.MostrarCambiosVelocidadBut_Click);
            // 
            // EspAereo
            // 
            this.EspAereo.BackColor = System.Drawing.Color.Black;
            this.EspAereo.Celdas = 12;
            this.EspAereo.ColorLineas = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(0)))));
            this.EspAereo.DistanciaSeguridad = 20D;
            this.EspAereo.EscalaAvion = 1F;
            this.EspAereo.Location = new System.Drawing.Point(542, 150);
            this.EspAereo.MostrarSeguridad = true;
            this.EspAereo.Name = "EspAereo";
            this.EspAereo.RadioClic = 14;
            this.EspAereo.Size = new System.Drawing.Size(750, 750);
            this.EspAereo.TabIndex = 23;
            this.EspAereo.TrayectoriasTodas = true;
            // 
            // _03_Espacio_Aereo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(20)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(1820, 1050);
            this.Controls.Add(this.EspAereo);
            this.Controls.Add(this.MostrarCambiosVelocidadBut);
            this.Controls.Add(this.CargarSimulacion);
            this.Controls.Add(this.Retrocedir);
            this.Controls.Add(this.GuardarSimulación);
            this.Controls.Add(this.CanviVelocitat);
            this.Controls.Add(this.Restartbut);
            this.Controls.Add(this.DataGridBut);
            this.Controls.Add(this.IniciarAutoSim);
            this.Controls.Add(this.DetenerAutoSim);
            this.Controls.Add(this.LoadBut);
            this.Controls.Add(this.CicloBut);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "_03_Espacio_Aereo";
            this.Text = "VOLAR | Espacio aéreo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button CicloBut;
        private System.Windows.Forms.Button LoadBut;
        private System.Windows.Forms.Timer simulacionTimer;
        private System.Windows.Forms.Button IniciarAutoSim;
        private System.Windows.Forms.Button DetenerAutoSim;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button DataGridBut;
        private System.Windows.Forms.Button Restartbut;
        private System.Windows.Forms.Button CanviVelocitat;
        private System.Windows.Forms.Button GuardarSimulación;
        private System.Windows.Forms.Button Retrocedir;
        private System.Windows.Forms.Button CargarSimulacion;
        private System.Windows.Forms.Button MostrarCambiosVelocidadBut;
        private RadarPanel EspAereo;
    }
}