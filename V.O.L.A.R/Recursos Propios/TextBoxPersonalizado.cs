
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace V.O.L.A.R
{
    public partial class TextBoxPersonalizado : UserControl
    {
        private TextBox textoInterno;

        // Colores VOLAR
        private Color colorFondo = Color.FromArgb(17, 29, 48);
        private Color colorTexto = Color.FromArgb(225, 230, 238);
        private Color colorPlaceholder = Color.FromArgb(138, 151, 168);
        private Color colorBorde = Color.FromArgb(30, 45, 68);
        private Color colorBordeFocus = Color.FromArgb(255, 138, 31);

        private int radioBorde = 10;
        private int grosorBorde = 1;

        private string placeholder = "";
        private bool password = false;
        private bool mostrandoPlaceholder = false;

        public TextBoxPersonalizado()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            Size = new Size(250, 40);
            BackColor = Color.FromArgb(11, 20, 34);
            Font = new Font("Segoe UI", 10f);

            CrearTextBox();
        }

        private void CrearTextBox()
        {
            textoInterno = new TextBox();

            textoInterno.BorderStyle = BorderStyle.None;
            textoInterno.BackColor = colorFondo;
            textoInterno.ForeColor = colorTexto;
            textoInterno.Font = Font;
            textoInterno.Location = new Point(12, 11);
            textoInterno.Width = Width - 24;
            textoInterno.Anchor = AnchorStyles.Top |
                                  AnchorStyles.Left |
                                  AnchorStyles.Right;

            textoInterno.TextChanged += (s, e) =>
            {
                if (!mostrandoPlaceholder)
                    OnTextChanged(EventArgs.Empty);
            };

            textoInterno.Enter += (s, e) =>
            {
                QuitarPlaceholder();
                Invalidate();
            };

            textoInterno.Leave += (s, e) =>
            {
                MostrarPlaceholder();
                Invalidate();
            };

            Controls.Add(textoInterno);

            MostrarPlaceholder();
        }

        // Texto público
        [Category("VOLAR")]
        public override string Text
        {
            get
            {
                if (textoInterno == null || mostrandoPlaceholder)
                    return "";

                return textoInterno.Text;
            }
            set
            {
                if (textoInterno == null)
                    return;

                textoInterno.Text = value;
                MostrarPlaceholder();
            }
        }

        // Placeholder
        [Category("VOLAR")]
        public string Placeholder
        {
            get => placeholder;
            set
            {
                placeholder = value;
                MostrarPlaceholder();
            }
        }

        // Contraseña
        [Category("VOLAR")]
        public bool Password
        {
            get => password;
            set
            {
                password = value;

                if (textoInterno != null)
                {
                    textoInterno.UseSystemPasswordChar = password;
                }
            }
        }

        // Solo lectura
        [Category("VOLAR")]
        public bool SoloLectura
        {
            get => textoInterno.ReadOnly;
            set => textoInterno.ReadOnly = value;
        }

        // Colores
        [Category("VOLAR")]
        public Color ColorFondo
        {
            get => colorFondo;
            set
            {
                colorFondo = value;

                if (textoInterno != null)
                    textoInterno.BackColor = value;

                Invalidate();
            }
        }

        [Category("VOLAR")]
        public Color ColorTexto
        {
            get => colorTexto;
            set
            {
                colorTexto = value;

                if (textoInterno != null)
                    textoInterno.ForeColor = value;
            }
        }

        [Category("VOLAR")]
        public Color ColorPlaceholder
        {
            get => colorPlaceholder;
            set
            {
                colorPlaceholder = value;
                Invalidate();
            }
        }

        [Category("VOLAR")]
        public Color ColorBorde
        {
            get => colorBorde;
            set
            {
                colorBorde = value;
                Invalidate();
            }
        }

        [Category("VOLAR")]
        public Color ColorBordeFocus
        {
            get => colorBordeFocus;
            set
            {
                colorBordeFocus = value;
                Invalidate();
            }
        }

        [Category("VOLAR")]
        public int RadioBorde
        {
            get => radioBorde;
            set
            {
                radioBorde = Math.Max(0, value);
                Invalidate();
            }
        }

        // Métodos del placeholder
        private void MostrarPlaceholder()
        {
            if (textoInterno == null)
                return;

            if (string.IsNullOrEmpty(textoInterno.Text) &&
                !textoInterno.Focused &&
                !string.IsNullOrEmpty(placeholder))
            {
                mostrandoPlaceholder = true;
                textoInterno.UseSystemPasswordChar = false;
                textoInterno.Text = placeholder;
                textoInterno.ForeColor = colorPlaceholder;
            }
        }

        private void QuitarPlaceholder()
        {
            if (textoInterno == null)
                return;

            if (mostrandoPlaceholder)
            {
                mostrandoPlaceholder = false;
                textoInterno.Clear();
                textoInterno.ForeColor = colorTexto;
                textoInterno.UseSystemPasswordChar = password;
            }
        }

        // Dibujo del control
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectangulo = new Rectangle(
                0,
                0,
                Width - 1,
                Height - 1
            );

            Color colorActual = textoInterno != null &&
                                textoInterno.Focused
                ? colorBordeFocus
                : colorBorde;

            using (GraphicsPath path = CrearRuta(rectangulo, radioBorde))
            using (SolidBrush fondo = new SolidBrush(colorFondo))
            using (Pen borde = new Pen(colorActual, grosorBorde))
            {
                e.Graphics.FillPath(fondo, path);
                e.Graphics.DrawPath(borde, path);
            }
        }

        private GraphicsPath CrearRuta(Rectangle rectangulo, int radio)
        {
            GraphicsPath path = new GraphicsPath();

            if (radio <= 0)
            {
                path.AddRectangle(rectangulo);
                return path;
            }

            int diametro = radio * 2;

            path.AddArc(rectangulo.X, rectangulo.Y,
                diametro, diametro, 180, 90);

            path.AddArc(rectangulo.Right - diametro,
                rectangulo.Y, diametro, diametro, 270, 90);

            path.AddArc(rectangulo.Right - diametro,
                rectangulo.Bottom - diametro,
                diametro, diametro, 0, 90);

            path.AddArc(rectangulo.X,
                rectangulo.Bottom - diametro,
                diametro, diametro, 90, 90);

            path.CloseFigure();

            return path;
        }

        // Ajustar tamaño
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (textoInterno != null)
            {
                textoInterno.Location = new Point(12, (Height - textoInterno.Height) / 2);
                textoInterno.Width = Width - 24;
            }

            Invalidate();
        }

        // Sincronizar fuente
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);

            if (textoInterno != null)
            {
                textoInterno.Font = Font;
                OnResize(EventArgs.Empty);
            }
        }
    }
}

