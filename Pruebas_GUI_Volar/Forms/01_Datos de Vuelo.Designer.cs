namespace Pruebas_GUI_Volar
{
    partial class Datos_de_Vuelo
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
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Vuelo A");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("Vuelo B");
            this.label1 = new System.Windows.Forms.Label();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.XoBox = new System.Windows.Forms.TextBox();
            this.YoBox = new System.Windows.Forms.TextBox();
            this.XfBox = new System.Windows.Forms.TextBox();
            this.YfBox = new System.Windows.Forms.TextBox();
            this.IdBox = new System.Windows.Forms.TextBox();
            this.VelBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.tituloVuelos = new System.Windows.Forms.Label();
            this.saveButton = new System.Windows.Forms.Button();
            this.Autocompletar = new System.Windows.Forms.Button();
            this.fileButton = new System.Windows.Forms.Button();
            this.EmailBox = new System.Windows.Forms.TextBox();
            this.TelefonoBox = new System.Windows.Forms.TextBox();
            this.NombreCompanyiaBox = new System.Windows.Forms.TextBox();
            this.Nombre_Companyia = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.panelFlightIdentity = new System.Windows.Forms.Panel(); // Crea la tarjeta visual para el identificador y la velocidad.
            this.panelInitialPosition = new System.Windows.Forms.Panel(); // Crea la tarjeta visual para las coordenadas iniciales.
            this.panelFinalPosition = new System.Windows.Forms.Panel(); // Crea la tarjeta visual para las coordenadas finales.
            this.panelCompany = new System.Windows.Forms.Panel(); // Crea la tarjeta visual para los datos de contacto.
            this.pictureBoxPlane = new System.Windows.Forms.PictureBox(); // Crea la ilustración aérea de la cabecera.
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPlane)).BeginInit(); // Prepara el control de imagen para configurar su recurso.
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1178, 208);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 32);
            this.label1.TabIndex = 0;
            // 
            // treeView1
            // 
            this.treeView1.BackColor = System.Drawing.Color.FromArgb(23, 38, 59);
            this.treeView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Left;
            this.treeView1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeView1.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.treeView1.FullRowSelect = true;
            this.treeView1.HideSelection = false;
            this.treeView1.LineColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.treeView1.Location = new System.Drawing.Point(0, 0);
            this.treeView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.treeView1.Name = "treeView1";
            treeNode7.Name = "flight_A";
            treeNode7.Text = "✈  Vuelo A";
            treeNode8.Name = "flight_B";
            treeNode8.Text = "✈  Vuelo B";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode7,
            treeNode8});
            this.treeView1.Size = new System.Drawing.Size(210, 660);
            this.treeView1.TabIndex = 2;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // XoBox
            // 
            this.XoBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.XoBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.XoBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.XoBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.XoBox.Location = new System.Drawing.Point(400, 203);
            this.XoBox.Name = "XoBox";
            this.XoBox.Size = new System.Drawing.Size(120, 36);
            this.XoBox.TabIndex = 3;
            // 
            // YoBox
            // 
            this.YoBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.YoBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.YoBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.YoBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.YoBox.Location = new System.Drawing.Point(627, 203);
            this.YoBox.Name = "YoBox";
            this.YoBox.Size = new System.Drawing.Size(120, 36);
            this.YoBox.TabIndex = 4;
            // 
            // XfBox
            // 
            this.XfBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.XfBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.XfBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.XfBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.XfBox.Location = new System.Drawing.Point(400, 333);
            this.XfBox.Name = "XfBox";
            this.XfBox.Size = new System.Drawing.Size(120, 36);
            this.XfBox.TabIndex = 5;
            // 
            // YfBox
            // 
            this.YfBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.YfBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.YfBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.YfBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.YfBox.Location = new System.Drawing.Point(627, 333);
            this.YfBox.Name = "YfBox";
            this.YfBox.Size = new System.Drawing.Size(120, 36);
            this.YfBox.TabIndex = 6;
            // 
            // IdBox
            // 
            this.IdBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.IdBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IdBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.IdBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdBox.Location = new System.Drawing.Point(310, 96);
            this.IdBox.Name = "IdBox";
            this.IdBox.Size = new System.Drawing.Size(140, 36);
            this.IdBox.TabIndex = 7;
            // 
            // VelBox
            // 
            this.VelBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.VelBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.VelBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.VelBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VelBox.Location = new System.Drawing.Point(600, 96);
            this.VelBox.Name = "VelBox";
            this.VelBox.Size = new System.Drawing.Size(160, 36);
            this.VelBox.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(174, 190, 207);
            this.label2.Location = new System.Drawing.Point(310, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 32);
            this.label2.TabIndex = 9;
            this.label2.Text = "ID de vuelo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(174, 190, 207);
            this.label3.Location = new System.Drawing.Point(600, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 32);
            this.label3.TabIndex = 10;
            this.label3.Text = "Velocidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.label4.Location = new System.Drawing.Point(365, 208);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 32);
            this.label4.TabIndex = 11;
            this.label4.Text = "X:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(332, 520);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 32);
            this.label5.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(621, 197);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 32);
            this.label6.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(621, 358);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 32);
            this.label7.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = false;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.label8.Location = new System.Drawing.Point(254, 157);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(400, 28);
            this.label8.TabIndex = 15;
            this.label8.Text = "◉  POSICIÓN INICIAL";
            // 
            // label9
            // 
            this.label9.AutoSize = false;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.label9.Location = new System.Drawing.Point(254, 287);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(400, 28);
            this.label9.TabIndex = 16;
            this.label9.Text = "◎  POSICIÓN FINAL";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(513, 35);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(0, 32);
            this.label10.TabIndex = 17;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.label11.Location = new System.Drawing.Point(365, 338);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 32);
            this.label11.TabIndex = 18;
            this.label11.Text = "X:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.label12.Location = new System.Drawing.Point(592, 208);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 32);
            this.label12.TabIndex = 19;
            this.label12.Text = "Y:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.label13.Location = new System.Drawing.Point(592, 338);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(41, 32);
            this.label13.TabIndex = 20;
            this.label13.Text = "Y:";
            // 
            // tituloVuelos
            // 
            this.tituloVuelos.AutoSize = false;
            this.tituloVuelos.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tituloVuelos.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.tituloVuelos.Location = new System.Drawing.Point(296, 17);
            this.tituloVuelos.Name = "tituloVuelos";
            this.tituloVuelos.Size = new System.Drawing.Size(690, 42);
            this.tituloVuelos.TabIndex = 21;
            this.tituloVuelos.Text = "CONFIGURACIÓN DEL VUELO";
            this.tituloVuelos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // saveButton
            // 
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.saveButton.FlatAppearance.BorderSize = 0;
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveButton.ForeColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.saveButton.Location = new System.Drawing.Point(720, 565);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(245, 46);
            this.saveButton.TabIndex = 22;
            this.saveButton.Text = "✓  GUARDAR VUELO";
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // Autocompletar
            // 
            this.Autocompletar.BackColor = System.Drawing.Color.FromArgb(23, 38, 59);
            this.Autocompletar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.Autocompletar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Autocompletar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Autocompletar.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.Autocompletar.Location = new System.Drawing.Point(250, 565);
            this.Autocompletar.Name = "Autocompletar";
            this.Autocompletar.Size = new System.Drawing.Size(210, 46);
            this.Autocompletar.TabIndex = 23;
            this.Autocompletar.Text = "✦  COMPLETAR DATOS";
            this.Autocompletar.UseVisualStyleBackColor = false;
            this.Autocompletar.Click += new System.EventHandler(this.Autocompletar_Click);
            // 
            // fileButton
            // 
            this.fileButton.BackColor = System.Drawing.Color.FromArgb(23, 38, 59);
            this.fileButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.fileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fileButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileButton.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.fileButton.Location = new System.Drawing.Point(485, 565);
            this.fileButton.Name = "fileButton";
            this.fileButton.Size = new System.Drawing.Size(210, 46);
            this.fileButton.TabIndex = 24;
            this.fileButton.Text = "↥  IMPORTAR ARCHIVO";
            this.fileButton.UseVisualStyleBackColor = false;
            this.fileButton.Click += new System.EventHandler(this.fileButton_Click);
            // 
            // EmailBox
            // 
            this.EmailBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.EmailBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.EmailBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.EmailBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmailBox.Location = new System.Drawing.Point(685, 458);
            this.EmailBox.Name = "EmailBox";
            this.EmailBox.Size = new System.Drawing.Size(280, 36);
            this.EmailBox.TabIndex = 25;
            this.EmailBox.TextChanged += new System.EventHandler(this.EmailBox_TextChanged);
            // 
            // TelefonoBox
            // 
            this.TelefonoBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.TelefonoBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TelefonoBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.TelefonoBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TelefonoBox.Location = new System.Drawing.Point(480, 458);
            this.TelefonoBox.Name = "TelefonoBox";
            this.TelefonoBox.Size = new System.Drawing.Size(175, 36);
            this.TelefonoBox.TabIndex = 26;
            this.TelefonoBox.TextChanged += new System.EventHandler(this.TelefonoBox_TextChanged);
            // 
            // NombreCompanyiaBox
            // 
            this.NombreCompanyiaBox.BackColor = System.Drawing.Color.FromArgb(12, 25, 45);
            this.NombreCompanyiaBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NombreCompanyiaBox.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.NombreCompanyiaBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NombreCompanyiaBox.Location = new System.Drawing.Point(250, 458);
            this.NombreCompanyiaBox.Name = "NombreCompanyiaBox";
            this.NombreCompanyiaBox.Size = new System.Drawing.Size(190, 36);
            this.NombreCompanyiaBox.TabIndex = 27;
            this.NombreCompanyiaBox.TextChanged += new System.EventHandler(this.NombreCompanyiaBox_TextChanged);
            // 
            // Nombre_Companyia
            // 
            this.Nombre_Companyia.AutoSize = true;
            this.Nombre_Companyia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nombre_Companyia.ForeColor = System.Drawing.Color.FromArgb(174, 190, 207);
            this.Nombre_Companyia.Location = new System.Drawing.Point(250, 422);
            this.Nombre_Companyia.Name = "Nombre_Companyia";
            this.Nombre_Companyia.Size = new System.Drawing.Size(265, 32);
            this.Nombre_Companyia.TabIndex = 28;
            this.Nombre_Companyia.Text = "Nombre de la compañía";
            this.Nombre_Companyia.Click += new System.EventHandler(this.Nombre_Companyia_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(174, 190, 207);
            this.label14.Location = new System.Drawing.Point(480, 422);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(126, 32);
            this.label14.TabIndex = 29;
            this.label14.Text = "Teléfono";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(174, 190, 207);
            this.label15.Location = new System.Drawing.Point(685, 422);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(86, 32);
            this.label15.TabIndex = 30;
            this.label15.Text = "Correo electrónico";
            // 
            // Datos_de_Vuelo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.ClientSize = new System.Drawing.Size(1017, 660);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.Nombre_Companyia);
            this.Controls.Add(this.NombreCompanyiaBox);
            this.Controls.Add(this.TelefonoBox);
            this.Controls.Add(this.EmailBox);
            this.Controls.Add(this.fileButton);
            this.Controls.Add(this.Autocompletar);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.tituloVuelos);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.VelBox);
            this.Controls.Add(this.IdBox);
            this.Controls.Add(this.YfBox);
            this.Controls.Add(this.XfBox);
            this.Controls.Add(this.YoBox);
            this.Controls.Add(this.XoBox);
            this.Controls.Add(this.treeView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelFlightIdentity); // Añade la tarjeta de identificación detrás de sus campos.
            this.Controls.Add(this.panelInitialPosition); // Añade la tarjeta inicial detrás de sus coordenadas.
            this.Controls.Add(this.panelFinalPosition); // Añade la tarjeta final detrás de sus coordenadas.
            this.Controls.Add(this.panelCompany); // Añade la tarjeta de contacto detrás de sus campos.
            this.Controls.Add(this.pictureBoxPlane); // Añade la ilustración junto al encabezado.
            this.panelFlightIdentity.SendToBack(); // Coloca el panel de identificación detrás de los controles.
            this.panelInitialPosition.SendToBack(); // Coloca el panel inicial detrás de los controles.
            this.panelFinalPosition.SendToBack(); // Coloca el panel final detrás de los controles.
            this.panelCompany.SendToBack(); // Coloca el panel de contacto detrás de los controles.
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Datos_de_Vuelo";
            this.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.Text = "VOLAR | Datos del vuelo";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPlane)).EndInit(); // Completa la configuración de la imagen.
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.TextBox XoBox;
        private System.Windows.Forms.TextBox YoBox;
        private System.Windows.Forms.TextBox XfBox;
        private System.Windows.Forms.TextBox YfBox;
        private System.Windows.Forms.TextBox IdBox;
        private System.Windows.Forms.TextBox VelBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label tituloVuelos;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button Autocompletar;
        private System.Windows.Forms.Button fileButton;
        private System.Windows.Forms.TextBox EmailBox;
        private System.Windows.Forms.TextBox TelefonoBox;
        private System.Windows.Forms.TextBox NombreCompanyiaBox;
        private System.Windows.Forms.Label Nombre_Companyia;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel panelFlightIdentity; // Declara la tarjeta visual de identificación.
        private System.Windows.Forms.Panel panelInitialPosition; // Declara la tarjeta visual de posición inicial.
        private System.Windows.Forms.Panel panelFinalPosition; // Declara la tarjeta visual de posición final.
        private System.Windows.Forms.Panel panelCompany; // Declara la tarjeta visual de contacto.
        private System.Windows.Forms.PictureBox pictureBoxPlane; // Declara la ilustración de cabecera.
    }
}