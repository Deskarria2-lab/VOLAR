namespace Pruebas_GUI_Volar
{
    partial class AvisosBox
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
            this.titulo = new System.Windows.Forms.Label();
            this.av_text = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // titulo
            // 
            this.titulo.AutoSize = true;
            this.titulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titulo.ForeColor = System.Drawing.Color.FromArgb(255, 128, 0);
            this.titulo.Location = new System.Drawing.Point(123, 44);
            this.titulo.Name = "titulo";
            this.titulo.Size = new System.Drawing.Size(63, 20);
            this.titulo.TabIndex = 0;
            this.titulo.Text = "⚠  AVISO DEL SISTEMA";
            // 
            // av_text
            // 
            this.av_text.AutoSize = true;
            this.av_text.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.av_text.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.av_text.Location = new System.Drawing.Point(123, 178);
            this.av_text.Name = "av_text";
            this.av_text.Size = new System.Drawing.Size(51, 20);
            this.av_text.TabIndex = 1;
            this.av_text.Text = "Notificación";
            // 
            // AvisosBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.ClientSize = new System.Drawing.Size(636, 343);
            this.Controls.Add(this.av_text);
            this.Controls.Add(this.titulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "AvisosBox";
            this.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.Text = "VOLAR | Aviso";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titulo;
        private System.Windows.Forms.Label av_text;
    }
}