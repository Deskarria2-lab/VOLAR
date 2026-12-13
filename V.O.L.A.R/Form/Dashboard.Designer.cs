namespace V.O.L.A.R
{
    partial class Dashboard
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.radarPanel1 = new V.O.L.A.R.RadarPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_download = new V.O.L.A.R.BotonImagen();
            this.btn_deshacer = new V.O.L.A.R.BotonImagen();
            this.btn_step = new V.O.L.A.R.BotonImagen();
            this.btn_restart = new V.O.L.A.R.BotonImagen();
            this.btn_stop_simu = new V.O.L.A.R.BotonImagen();
            this.bt_start_simu = new V.O.L.A.R.BotonImagen();
            this.btn_Cargar_Datos_de_Vuelo = new V.O.L.A.R.BotonImagen();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.radarPanel1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // radarPanel1
            // 
            this.radarPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.radarPanel1.BackColor = System.Drawing.Color.Black;
            this.radarPanel1.Celdas = 12;
            this.radarPanel1.ColorLineas = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(0)))));
            this.radarPanel1.DistanciaSeguridad = 20D;
            this.radarPanel1.EscalaAvion = 1F;
            this.radarPanel1.Location = new System.Drawing.Point(403, 28);
            this.radarPanel1.MostrarSeguridad = true;
            this.radarPanel1.Name = "radarPanel1";
            this.radarPanel1.RadioClic = 14;
            this.radarPanel1.Size = new System.Drawing.Size(394, 394);
            this.radarPanel1.TabIndex = 0;
            this.radarPanel1.TrayectoriasTodas = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_download);
            this.panel1.Controls.Add(this.btn_deshacer);
            this.panel1.Controls.Add(this.btn_step);
            this.panel1.Controls.Add(this.btn_restart);
            this.panel1.Controls.Add(this.btn_stop_simu);
            this.panel1.Controls.Add(this.bt_start_simu);
            this.panel1.Controls.Add(this.btn_Cargar_Datos_de_Vuelo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(3, 28);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(394, 419);
            this.panel1.TabIndex = 1;
            // 
            // btn_download
            // 
            this.btn_download.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_download.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_download.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_download.ColorDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(81)))), ((int)(((byte)(95)))));
            this.btn_download.ColorFocus = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_download.ColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_download.ColorPulsado = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(110)))), ((int)(((byte)(10)))));
            this.btn_download.ColorTexto = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_download.ColorTextoDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(151)))), ((int)(((byte)(168)))));
            this.btn_download.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_download.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_download.DuracionAnimacion = 140;
            this.btn_download.Esquina = 10;
            this.btn_download.FlatAppearance.BorderSize = 0;
            this.btn_download.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_download.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_download.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_download.GrosorBorde = 0;
            this.btn_download.Icono = null;
            this.btn_download.IconoHover = null;
            this.btn_download.ImgDeshabilitado = null;
            this.btn_download.ImgHover = null;
            this.btn_download.ImgNormal = null;
            this.btn_download.ImgPulsado = null;
            this.btn_download.Location = new System.Drawing.Point(0, 228);
            this.btn_download.MargenHorizontal = 12;
            this.btn_download.MostrarFocus = true;
            this.btn_download.Name = "btn_download";
            this.btn_download.RadioBorde = 8;
            this.btn_download.SeparacionIcono = 10;
            this.btn_download.Size = new System.Drawing.Size(394, 38);
            this.btn_download.Sombra = false;
            this.btn_download.TabIndex = 6;
            this.btn_download.TamanoIcono = 32;
            this.btn_download.Text = "Descargar registros de vuelo";
            this.btn_download.UseVisualStyleBackColor = false;
            // 
            // btn_deshacer
            // 
            this.btn_deshacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_deshacer.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_deshacer.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_deshacer.ColorDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(81)))), ((int)(((byte)(95)))));
            this.btn_deshacer.ColorFocus = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_deshacer.ColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_deshacer.ColorPulsado = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(110)))), ((int)(((byte)(10)))));
            this.btn_deshacer.ColorTexto = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_deshacer.ColorTextoDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(151)))), ((int)(((byte)(168)))));
            this.btn_deshacer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_deshacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_deshacer.DuracionAnimacion = 140;
            this.btn_deshacer.Esquina = 10;
            this.btn_deshacer.FlatAppearance.BorderSize = 0;
            this.btn_deshacer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_deshacer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_deshacer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_deshacer.GrosorBorde = 0;
            this.btn_deshacer.Icono = null;
            this.btn_deshacer.IconoHover = null;
            this.btn_deshacer.ImgDeshabilitado = null;
            this.btn_deshacer.ImgHover = null;
            this.btn_deshacer.ImgNormal = null;
            this.btn_deshacer.ImgPulsado = null;
            this.btn_deshacer.Location = new System.Drawing.Point(0, 190);
            this.btn_deshacer.MargenHorizontal = 12;
            this.btn_deshacer.MostrarFocus = true;
            this.btn_deshacer.Name = "btn_deshacer";
            this.btn_deshacer.RadioBorde = 8;
            this.btn_deshacer.SeparacionIcono = 10;
            this.btn_deshacer.Size = new System.Drawing.Size(394, 38);
            this.btn_deshacer.Sombra = false;
            this.btn_deshacer.TabIndex = 5;
            this.btn_deshacer.TamanoIcono = 32;
            this.btn_deshacer.Text = "Ultima posicion global";
            this.btn_deshacer.UseVisualStyleBackColor = false;
            // 
            // btn_step
            // 
            this.btn_step.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_step.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_step.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_step.ColorDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(81)))), ((int)(((byte)(95)))));
            this.btn_step.ColorFocus = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_step.ColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_step.ColorPulsado = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(110)))), ((int)(((byte)(10)))));
            this.btn_step.ColorTexto = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_step.ColorTextoDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(151)))), ((int)(((byte)(168)))));
            this.btn_step.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_step.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_step.DuracionAnimacion = 140;
            this.btn_step.Esquina = 10;
            this.btn_step.FlatAppearance.BorderSize = 0;
            this.btn_step.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_step.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_step.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_step.GrosorBorde = 0;
            this.btn_step.Icono = null;
            this.btn_step.IconoHover = null;
            this.btn_step.ImgDeshabilitado = null;
            this.btn_step.ImgHover = null;
            this.btn_step.ImgNormal = null;
            this.btn_step.ImgPulsado = null;
            this.btn_step.Location = new System.Drawing.Point(0, 152);
            this.btn_step.MargenHorizontal = 12;
            this.btn_step.MostrarFocus = true;
            this.btn_step.Name = "btn_step";
            this.btn_step.RadioBorde = 8;
            this.btn_step.SeparacionIcono = 10;
            this.btn_step.Size = new System.Drawing.Size(394, 38);
            this.btn_step.Sombra = false;
            this.btn_step.TabIndex = 4;
            this.btn_step.TamanoIcono = 32;
            this.btn_step.Text = "Un ciclo de simulacion";
            this.btn_step.UseVisualStyleBackColor = false;
            // 
            // btn_restart
            // 
            this.btn_restart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_restart.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_restart.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_restart.ColorDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(81)))), ((int)(((byte)(95)))));
            this.btn_restart.ColorFocus = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_restart.ColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_restart.ColorPulsado = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(110)))), ((int)(((byte)(10)))));
            this.btn_restart.ColorTexto = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_restart.ColorTextoDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(151)))), ((int)(((byte)(168)))));
            this.btn_restart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_restart.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_restart.DuracionAnimacion = 140;
            this.btn_restart.Esquina = 10;
            this.btn_restart.FlatAppearance.BorderSize = 0;
            this.btn_restart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_restart.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_restart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_restart.GrosorBorde = 0;
            this.btn_restart.Icono = null;
            this.btn_restart.IconoHover = null;
            this.btn_restart.ImgDeshabilitado = null;
            this.btn_restart.ImgHover = null;
            this.btn_restart.ImgNormal = null;
            this.btn_restart.ImgPulsado = null;
            this.btn_restart.Location = new System.Drawing.Point(0, 114);
            this.btn_restart.MargenHorizontal = 12;
            this.btn_restart.MostrarFocus = true;
            this.btn_restart.Name = "btn_restart";
            this.btn_restart.RadioBorde = 8;
            this.btn_restart.SeparacionIcono = 10;
            this.btn_restart.Size = new System.Drawing.Size(394, 38);
            this.btn_restart.Sombra = false;
            this.btn_restart.TabIndex = 3;
            this.btn_restart.TamanoIcono = 32;
            this.btn_restart.Text = "Reiniciar SImulacion";
            this.btn_restart.UseVisualStyleBackColor = false;
            // 
            // btn_stop_simu
            // 
            this.btn_stop_simu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_stop_simu.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_stop_simu.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_stop_simu.ColorDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(81)))), ((int)(((byte)(95)))));
            this.btn_stop_simu.ColorFocus = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_stop_simu.ColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_stop_simu.ColorPulsado = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(110)))), ((int)(((byte)(10)))));
            this.btn_stop_simu.ColorTexto = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_stop_simu.ColorTextoDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(151)))), ((int)(((byte)(168)))));
            this.btn_stop_simu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_stop_simu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_stop_simu.DuracionAnimacion = 140;
            this.btn_stop_simu.Esquina = 10;
            this.btn_stop_simu.FlatAppearance.BorderSize = 0;
            this.btn_stop_simu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_stop_simu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_stop_simu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_stop_simu.GrosorBorde = 0;
            this.btn_stop_simu.Icono = null;
            this.btn_stop_simu.IconoHover = null;
            this.btn_stop_simu.ImgDeshabilitado = null;
            this.btn_stop_simu.ImgHover = null;
            this.btn_stop_simu.ImgNormal = null;
            this.btn_stop_simu.ImgPulsado = null;
            this.btn_stop_simu.Location = new System.Drawing.Point(0, 76);
            this.btn_stop_simu.MargenHorizontal = 12;
            this.btn_stop_simu.MostrarFocus = true;
            this.btn_stop_simu.Name = "btn_stop_simu";
            this.btn_stop_simu.RadioBorde = 8;
            this.btn_stop_simu.SeparacionIcono = 10;
            this.btn_stop_simu.Size = new System.Drawing.Size(394, 38);
            this.btn_stop_simu.Sombra = false;
            this.btn_stop_simu.TabIndex = 2;
            this.btn_stop_simu.TamanoIcono = 32;
            this.btn_stop_simu.Text = "Detener Simulacion";
            this.btn_stop_simu.UseVisualStyleBackColor = false;
            // 
            // bt_start_simu
            // 
            this.bt_start_simu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.bt_start_simu.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.bt_start_simu.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.bt_start_simu.ColorDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(81)))), ((int)(((byte)(95)))));
            this.bt_start_simu.ColorFocus = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.bt_start_simu.ColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.bt_start_simu.ColorPulsado = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(110)))), ((int)(((byte)(10)))));
            this.bt_start_simu.ColorTexto = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.bt_start_simu.ColorTextoDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(151)))), ((int)(((byte)(168)))));
            this.bt_start_simu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bt_start_simu.Dock = System.Windows.Forms.DockStyle.Top;
            this.bt_start_simu.DuracionAnimacion = 140;
            this.bt_start_simu.Esquina = 10;
            this.bt_start_simu.FlatAppearance.BorderSize = 0;
            this.bt_start_simu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_start_simu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.bt_start_simu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.bt_start_simu.GrosorBorde = 0;
            this.bt_start_simu.Icono = null;
            this.bt_start_simu.IconoHover = null;
            this.bt_start_simu.ImgDeshabilitado = null;
            this.bt_start_simu.ImgHover = null;
            this.bt_start_simu.ImgNormal = null;
            this.bt_start_simu.ImgPulsado = null;
            this.bt_start_simu.Location = new System.Drawing.Point(0, 38);
            this.bt_start_simu.MargenHorizontal = 12;
            this.bt_start_simu.MostrarFocus = true;
            this.bt_start_simu.Name = "bt_start_simu";
            this.bt_start_simu.RadioBorde = 8;
            this.bt_start_simu.SeparacionIcono = 10;
            this.bt_start_simu.Size = new System.Drawing.Size(394, 38);
            this.bt_start_simu.Sombra = false;
            this.bt_start_simu.TabIndex = 1;
            this.bt_start_simu.TamanoIcono = 32;
            this.bt_start_simu.Text = "Comenzar Simulacion";
            this.bt_start_simu.UseVisualStyleBackColor = false;
            // 
            // btn_Cargar_Datos_de_Vuelo
            // 
            this.btn_Cargar_Datos_de_Vuelo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorBorde = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(138)))), ((int)(((byte)(31)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(81)))), ((int)(((byte)(95)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorFocus = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorHover = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(64)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorPulsado = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(110)))), ((int)(((byte)(10)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorTexto = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_Cargar_Datos_de_Vuelo.ColorTextoDeshabilitado = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(151)))), ((int)(((byte)(168)))));
            this.btn_Cargar_Datos_de_Vuelo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cargar_Datos_de_Vuelo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Cargar_Datos_de_Vuelo.DuracionAnimacion = 140;
            this.btn_Cargar_Datos_de_Vuelo.Esquina = 10;
            this.btn_Cargar_Datos_de_Vuelo.FlatAppearance.BorderSize = 0;
            this.btn_Cargar_Datos_de_Vuelo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cargar_Datos_de_Vuelo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_Cargar_Datos_de_Vuelo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.btn_Cargar_Datos_de_Vuelo.GrosorBorde = 0;
            this.btn_Cargar_Datos_de_Vuelo.Icono = null;
            this.btn_Cargar_Datos_de_Vuelo.IconoHover = null;
            this.btn_Cargar_Datos_de_Vuelo.ImgDeshabilitado = null;
            this.btn_Cargar_Datos_de_Vuelo.ImgHover = null;
            this.btn_Cargar_Datos_de_Vuelo.ImgNormal = null;
            this.btn_Cargar_Datos_de_Vuelo.ImgPulsado = null;
            this.btn_Cargar_Datos_de_Vuelo.Location = new System.Drawing.Point(0, 0);
            this.btn_Cargar_Datos_de_Vuelo.MargenHorizontal = 12;
            this.btn_Cargar_Datos_de_Vuelo.MostrarFocus = true;
            this.btn_Cargar_Datos_de_Vuelo.Name = "btn_Cargar_Datos_de_Vuelo";
            this.btn_Cargar_Datos_de_Vuelo.RadioBorde = 8;
            this.btn_Cargar_Datos_de_Vuelo.SeparacionIcono = 10;
            this.btn_Cargar_Datos_de_Vuelo.Size = new System.Drawing.Size(394, 38);
            this.btn_Cargar_Datos_de_Vuelo.Sombra = false;
            this.btn_Cargar_Datos_de_Vuelo.TabIndex = 0;
            this.btn_Cargar_Datos_de_Vuelo.TamanoIcono = 32;
            this.btn_Cargar_Datos_de_Vuelo.Text = "Cargar Datos de Vuelo";
            this.btn_Cargar_Datos_de_Vuelo.UseVisualStyleBackColor = false;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private RadarPanel radarPanel1;
        private System.Windows.Forms.Panel panel1;
        private BotonImagen btn_deshacer;
        private BotonImagen btn_step;
        private BotonImagen btn_restart;
        private BotonImagen btn_stop_simu;
        private BotonImagen bt_start_simu;
        private BotonImagen btn_Cargar_Datos_de_Vuelo;
        private BotonImagen btn_download;
    }
}