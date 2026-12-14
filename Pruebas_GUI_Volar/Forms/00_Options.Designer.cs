namespace Pruebas_GUI_Volar
{
    partial class Options
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.datosDeVueloToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dSegYTCicloToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.espacioAereoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelHero = new System.Windows.Forms.Panel(); // Crea la tarjeta principal de bienvenida.
            this.panelHeroAccent = new System.Windows.Forms.Panel(); // Crea la franja de color de la tarjeta.
            this.pictureBoxPlane = new System.Windows.Forms.PictureBox(); // Muestra el avión como imagen decorativa.
            this.label3 = new System.Windows.Forms.Label(); // Muestra la descripción breve de la aplicación.
            this.label4 = new System.Windows.Forms.Label(); // Indica visualmente cómo empezar.
            this.menuStrip1.SuspendLayout();
            this.panelHero.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(23, 38, 59);
            this.menuStrip1.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.opcionesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(23, 38, 59); // Integra la opción principal con la barra oscura.
            this.opcionesToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248); // Mantiene legible el nombre de navegación.
            this.opcionesToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))); // Destaca la navegación principal.
            //
            // opcionesToolStripMenuItem
            //
            this.opcionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.datosDeVueloToolStripMenuItem,
            this.dSegYTCicloToolStripMenuItem,
            this.espacioAereoToolStripMenuItem});
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(85, 24);
            this.opcionesToolStripMenuItem.Text = "NAVEGACIÓN";
            this.opcionesToolStripMenuItem.DropDown.BackColor = System.Drawing.Color.FromArgb(23, 38, 59); // Mantiene el desplegable dentro de la paleta VOLAR.
            this.opcionesToolStripMenuItem.DropDown.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248); // Asegura contraste en las opciones.
            //
            // datosDeVueloToolStripMenuItem
            //
            this.datosDeVueloToolStripMenuItem.Name = "datosDeVueloToolStripMenuItem";
            this.datosDeVueloToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.datosDeVueloToolStripMenuItem.Text = "✈  Datos de vuelo";
            this.datosDeVueloToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(23, 38, 59); // Aplica el fondo oscuro al acceso de vuelos.
            this.datosDeVueloToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248); // Aplica texto claro al acceso de vuelos.
            this.datosDeVueloToolStripMenuItem.Click += new System.EventHandler(this.datosDeVueloToolStripMenuItem_Click);
            //
            // dSegYTCicloToolStripMenuItem
            //
            this.dSegYTCicloToolStripMenuItem.Name = "dSegYTCicloToolStripMenuItem";
            this.dSegYTCicloToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.dSegYTCicloToolStripMenuItem.Text = "◈  Seguridad y ciclo";
            this.dSegYTCicloToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(23, 38, 59); // Aplica el fondo oscuro al acceso de seguridad.
            this.dSegYTCicloToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248); // Aplica texto claro al acceso de seguridad.
            this.dSegYTCicloToolStripMenuItem.Click += new System.EventHandler(this.dSegYTCicloToolStripMenuItem_Click);
            //
            // espacioAereoToolStripMenuItem
            //
            this.espacioAereoToolStripMenuItem.Name = "espacioAereoToolStripMenuItem";
            this.espacioAereoToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.espacioAereoToolStripMenuItem.Text = "◎  Espacio aéreo";
            this.espacioAereoToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(23, 38, 59); // Aplica el fondo oscuro al acceso de simulación.
            this.espacioAereoToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248); // Aplica texto claro al acceso de simulación.
            this.espacioAereoToolStripMenuItem.Click += new System.EventHandler(this.espacioAereoToolStripMenuItem_Click);
            //
            // label1
            //
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = false; // Mantiene el título centrado dentro de un área fija.
            this.label1.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))); // Usa una tipografía amplia para la marca.
            this.label1.ForeColor = System.Drawing.Color.FromArgb(66, 185, 245);
            this.label1.Location = new System.Drawing.Point(18, 123); // Sitúa la marca debajo de la ilustración.
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(660, 66); // Da espacio suficiente al título central.
            this.label1.TabIndex = 1;
            this.label1.Text = "VOLAR"; // Deja el avión como ilustración independiente.
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // label2
            //
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = false; // Ajusta la descripción a la anchura de la tarjeta.
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(234, 241, 248); // Resalta el subtítulo principal.
            this.label2.Location = new System.Drawing.Point(28, 191); // Coloca el subtítulo bajo el nombre de la marca.
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(640, 34); // Centra el subtítulo en la tarjeta.
            this.label2.TabIndex = 2;
            this.label2.Text = "CENTRO DE CONTROL AÉREO"; // Identifica claramente la función de la aplicación.
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // panelHero
            //
            this.panelHero.BackColor = System.Drawing.Color.FromArgb(23, 38, 59); // Da profundidad a la tarjeta sobre el fondo.
            this.panelHero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; // Separa suavemente la tarjeta del fondo.
            this.panelHero.Location = new System.Drawing.Point(52, 48); // Centra la tarjeta dentro de la ventana.
            this.panelHero.Name = "panelHero"; // Asigna el nombre del contenedor visual.
            this.panelHero.Size = new System.Drawing.Size(696, 362); // Deja un margen alrededor del contenido.
            this.panelHero.TabIndex = 3; // Define la posición del contenedor en el orden de tabulación.
            this.panelHero.Controls.Add(this.panelHeroAccent); // Añade la franja decorativa a la tarjeta.
            this.panelHero.Controls.Add(this.pictureBoxPlane); // Añade la ilustración del avión a la tarjeta.
            this.panelHero.Controls.Add(this.label1); // Añade el nombre de la aplicación a la tarjeta.
            this.panelHero.Controls.Add(this.label2); // Añade el subtítulo a la tarjeta.
            this.panelHero.Controls.Add(this.label3); // Añade la descripción a la tarjeta.
            this.panelHero.Controls.Add(this.label4); // Añade la indicación para empezar.
            //
            // panelHeroAccent
            //
            this.panelHeroAccent.BackColor = System.Drawing.Color.FromArgb(66, 185, 245); // Usa el cian corporativo como detalle visual.
            this.panelHeroAccent.Location = new System.Drawing.Point(0, 0); // Alinea la franja con el borde de la tarjeta.
            this.panelHeroAccent.Name = "panelHeroAccent"; // Asigna el nombre de la franja decorativa.
            this.panelHeroAccent.Size = new System.Drawing.Size(6, 362); // Extiende el acento a lo alto de la tarjeta.
            this.panelHeroAccent.TabIndex = 0; // Mantiene la franja fuera del orden de tabulación.
            //
            // pictureBoxPlane
            //
            this.pictureBoxPlane.BackColor = System.Drawing.Color.FromArgb(23, 38, 59); // Integra el fondo de la imagen con la tarjeta.
            this.pictureBoxPlane.Image = global::Pruebas_GUI_Volar.Properties.Resources.avion_40; // Reutiliza el avión ya incluido en el proyecto.
            this.pictureBoxPlane.Location = new System.Drawing.Point(308, 30); // Centra la ilustración encima del título.
            this.pictureBoxPlane.Name = "pictureBoxPlane"; // Asigna el nombre del control de imagen.
            this.pictureBoxPlane.Size = new System.Drawing.Size(80, 80); // Da protagonismo al dibujo del avión.
            this.pictureBoxPlane.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom; // Evita deformar la ilustración.
            this.pictureBoxPlane.TabIndex = 4; // Registra el control de imagen en el orden de tabulación.
            this.pictureBoxPlane.TabStop = false; // Evita que la imagen reciba el foco del teclado.
            //
            // label3
            //
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None; // Mantiene la descripción centrada dentro de la tarjeta.
            this.label3.AutoSize = false; // Conserva una altura fija para la descripción.
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))); // Usa una fuente cómoda para leer la descripción.
            this.label3.ForeColor = System.Drawing.Color.FromArgb(174, 190, 207); // Distingue la descripción del título.
            this.label3.Location = new System.Drawing.Point(48, 239); // Coloca la descripción debajo del subtítulo.
            this.label3.Name = "label3"; // Asigna el nombre de la etiqueta descriptiva.
            this.label3.Size = new System.Drawing.Size(600, 42); // Permite que la descripción se distribuya en dos líneas si hace falta.
            this.label3.TabIndex = 5; // Registra la descripción en el orden de tabulación.
            this.label3.Text = "Planifica rutas, prepara tus vuelos y sigue cada avión en tiempo real."; // Resume las tareas disponibles.
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; // Centra la descripción.
            //
            // label4
            //
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None; // Mantiene la guía centrada dentro de la tarjeta.
            this.label4.AutoSize = false; // Conserva una altura fija para la guía.
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))); // Destaca la acción inicial.
            this.label4.ForeColor = System.Drawing.Color.FromArgb(255, 128, 0); // Usa el naranja corporativo para la indicación.
            this.label4.Location = new System.Drawing.Point(48, 306); // Sitúa la indicación al pie de la tarjeta.
            this.label4.Name = "label4"; // Asigna el nombre de la guía de inicio.
            this.label4.Size = new System.Drawing.Size(600, 28); // Centra la guía sin cambiar la ventana.
            this.label4.TabIndex = 6; // Registra la guía en el orden de tabulación.
            this.label4.Text = "EMPIEZA AQUÍ   ›   NAVEGACIÓN  →  DATOS DE VUELO"; // Indica qué opción abrir primero.
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; // Centra la indicación visual.
            // 
            // Options
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelHero); // Muestra la tarjeta de bienvenida como contenido principal.
            this.Controls.Add(this.menuStrip1);
            this.panelHeroAccent.SendToBack(); // Mantiene la franja detrás del contenido de la tarjeta.
            this.panelHero.SendToBack(); // Mantiene la tarjeta detrás de la imagen y los textos.
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Options";
            this.Text = "VOLAR | Centro de control";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelHero.ResumeLayout(false); // Reactiva el diseño de la tarjeta tras configurar sus controles.
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem datosDeVueloToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dSegYTCicloToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem espacioAereoToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelHero; // Declara la tarjeta principal de bienvenida.
        private System.Windows.Forms.Panel panelHeroAccent; // Declara la franja decorativa de la tarjeta.
        private System.Windows.Forms.PictureBox pictureBoxPlane; // Declara la ilustración del avión.
        private System.Windows.Forms.Label label3; // Declara la descripción de la aplicación.
        private System.Windows.Forms.Label label4; // Declara la indicación visual para empezar.
    }
}

