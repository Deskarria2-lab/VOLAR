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
            this.treeView1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.treeView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Left;
            this.treeView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.treeView1.Location = new System.Drawing.Point(0, 0);
            this.treeView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.treeView1.Name = "treeView1";
            treeNode7.Name = "flight_A";
            treeNode7.Text = "Vuelo A";
            treeNode8.Name = "flight_B";
            treeNode8.Text = "Vuelo B";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode7,
            treeNode8});
            this.treeView1.Size = new System.Drawing.Size(210, 660);
            this.treeView1.TabIndex = 2;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // XoBox
            // 
            this.XoBox.Location = new System.Drawing.Point(438, 190);
            this.XoBox.Name = "XoBox";
            this.XoBox.Size = new System.Drawing.Size(100, 38);
            this.XoBox.TabIndex = 3;
            // 
            // YoBox
            // 
            this.YoBox.Location = new System.Drawing.Point(680, 190);
            this.YoBox.Name = "YoBox";
            this.YoBox.Size = new System.Drawing.Size(100, 38);
            this.YoBox.TabIndex = 4;
            // 
            // XfBox
            // 
            this.XfBox.Location = new System.Drawing.Point(438, 351);
            this.XfBox.Name = "XfBox";
            this.XfBox.Size = new System.Drawing.Size(100, 38);
            this.XfBox.TabIndex = 5;
            // 
            // YfBox
            // 
            this.YfBox.Location = new System.Drawing.Point(680, 351);
            this.YfBox.Name = "YfBox";
            this.YfBox.Size = new System.Drawing.Size(100, 38);
            this.YfBox.TabIndex = 6;
            // 
            // IdBox
            // 
            this.IdBox.Location = new System.Drawing.Point(438, 31);
            this.IdBox.Name = "IdBox";
            this.IdBox.Size = new System.Drawing.Size(100, 38);
            this.IdBox.TabIndex = 7;
            // 
            // VelBox
            // 
            this.VelBox.Location = new System.Drawing.Point(680, 34);
            this.VelBox.Name = "VelBox";
            this.VelBox.Size = new System.Drawing.Size(100, 38);
            this.VelBox.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(404, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 32);
            this.label2.TabIndex = 9;
            this.label2.Text = "Id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(571, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 32);
            this.label3.TabIndex = 10;
            this.label3.Text = "Velocidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(401, 197);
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
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(281, 119);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(204, 32);
            this.label8.TabIndex = 15;
            this.label8.Text = "Posicion Inicial";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(283, 307);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(193, 32);
            this.label9.TabIndex = 16;
            this.label9.Text = "Posicion Final";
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
            this.label11.Location = new System.Drawing.Point(401, 358);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 32);
            this.label11.TabIndex = 18;
            this.label11.Text = "X:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(649, 197);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 32);
            this.label12.TabIndex = 19;
            this.label12.Text = "Y:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(649, 358);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(41, 32);
            this.label13.TabIndex = 20;
            this.label13.Text = "Y:";
            // 
            // tituloVuelos
            // 
            this.tituloVuelos.AutoSize = true;
            this.tituloVuelos.Location = new System.Drawing.Point(492, 35);
            this.tituloVuelos.Name = "tituloVuelos";
            this.tituloVuelos.Size = new System.Drawing.Size(0, 32);
            this.tituloVuelos.TabIndex = 21;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(766, 565);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(108, 44);
            this.saveButton.TabIndex = 22;
            this.saveButton.Text = "Guardar";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // Autocompletar
            // 
            this.Autocompletar.Location = new System.Drawing.Point(241, 565);
            this.Autocompletar.Name = "Autocompletar";
            this.Autocompletar.Size = new System.Drawing.Size(193, 44);
            this.Autocompletar.TabIndex = 23;
            this.Autocompletar.Text = "Autocompletar";
            this.Autocompletar.UseVisualStyleBackColor = true;
            this.Autocompletar.Click += new System.EventHandler(this.Autocompletar_Click);
            // 
            // fileButton
            // 
            this.fileButton.Location = new System.Drawing.Point(498, 565);
            this.fileButton.Name = "fileButton";
            this.fileButton.Size = new System.Drawing.Size(173, 44);
            this.fileButton.TabIndex = 24;
            this.fileButton.Text = "Introducir Fichero";
            this.fileButton.UseVisualStyleBackColor = true;
            this.fileButton.Click += new System.EventHandler(this.fileButton_Click);
            // 
            // EmailBox
            // 
            this.EmailBox.Location = new System.Drawing.Point(733, 473);
            this.EmailBox.Name = "EmailBox";
            this.EmailBox.Size = new System.Drawing.Size(176, 38);
            this.EmailBox.TabIndex = 25;
            this.EmailBox.TextChanged += new System.EventHandler(this.EmailBox_TextChanged);
            // 
            // TelefonoBox
            // 
            this.TelefonoBox.Location = new System.Drawing.Point(498, 473);
            this.TelefonoBox.Name = "TelefonoBox";
            this.TelefonoBox.Size = new System.Drawing.Size(173, 38);
            this.TelefonoBox.TabIndex = 26;
            this.TelefonoBox.TextChanged += new System.EventHandler(this.TelefonoBox_TextChanged);
            // 
            // NombreCompanyiaBox
            // 
            this.NombreCompanyiaBox.Location = new System.Drawing.Point(241, 473);
            this.NombreCompanyiaBox.Name = "NombreCompanyiaBox";
            this.NombreCompanyiaBox.Size = new System.Drawing.Size(193, 38);
            this.NombreCompanyiaBox.TabIndex = 27;
            this.NombreCompanyiaBox.TextChanged += new System.EventHandler(this.NombreCompanyiaBox_TextChanged);
            // 
            // Nombre_Companyia
            // 
            this.Nombre_Companyia.AutoSize = true;
            this.Nombre_Companyia.Location = new System.Drawing.Point(211, 421);
            this.Nombre_Companyia.Name = "Nombre_Companyia";
            this.Nombre_Companyia.Size = new System.Drawing.Size(265, 32);
            this.Nombre_Companyia.TabIndex = 28;
            this.Nombre_Companyia.Text = "Nombre Companyia";
            this.Nombre_Companyia.Click += new System.EventHandler(this.Nombre_Companyia_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(498, 421);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(126, 32);
            this.label14.TabIndex = 29;
            this.label14.Text = "Telefono";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(733, 421);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(86, 32);
            this.label15.TabIndex = 30;
            this.label15.Text = "Email";
            // 
            // Datos_de_Vuelo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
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
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Datos_de_Vuelo";
            this.Text = "Datos_de_Vuelo";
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
    }
}