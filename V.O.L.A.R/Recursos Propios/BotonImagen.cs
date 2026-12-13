
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace V.O.L.A.R
{
    public class BotonImagen : Button
    {
        // =====================================================
        // 1. IMAGENES
        // =====================================================

        private Image _normal;
        private Image _hover;
        private Image _pulsado;
        private Image _deshab;
        private Image _icono;
        private Image _iconoHover;

        // =====================================================
        // 2. PALETA VOLAR
        // =====================================================

        private Color _colorBase = Color.FromArgb(255, 138, 31);
        private Color _colorHover = Color.FromArgb(255, 160, 64);
        private Color _colorPulsado = Color.FromArgb(220, 110, 10);

        private Color _colorBorde = Color.FromArgb(255, 138, 31);
        private Color _colorTexto = Color.FromArgb(11, 20, 34);

        private Color _colorDeshabilitado = Color.FromArgb(68, 81, 95);
        private Color _colorTextoDeshabilitado = Color.FromArgb(138, 151, 168);

        private Color _colorFocus = Color.FromArgb(255, 160, 64);

        // =====================================================
        // 3. CONFIGURACION VISUAL
        // =====================================================

        private int _radioBorde = 8;
        private int _esquina = 10;
        private int _grosorBorde = 0;

        private int _tamanoIcono = 32;
        private int _separacionIcono = 10;
        private int _margenHorizontal = 12;

        private bool _sombra = false;
        private bool _mostrarFocus = true;

        // =====================================================
        // 4. ANIMACIONES
        // =====================================================

        private int _duracionAnimacion = 140;

        private bool _encima;
        private bool _abajo;

        private float _hoverActual;
        private float _hoverObjetivo;

        private float _pulsadoActual;
        private float _pulsadoObjetivo;

        private readonly Timer _timer;

        // =====================================================
        // 5. PROPIEDADES: IMAGENES
        // =====================================================

        [Category("VOLAR - Imagenes")]
        [Description("Imagen normal del boton.")]
        public Image ImgNormal
        {
            get { return _normal; }
            set { Set(ref _normal, value); }
        }

        [Category("VOLAR - Imagenes")]
        public Image ImgHover
        {
            get { return _hover; }
            set { Set(ref _hover, value); }
        }

        [Category("VOLAR - Imagenes")]
        public Image ImgPulsado
        {
            get { return _pulsado; }
            set { Set(ref _pulsado, value); }
        }

        [Category("VOLAR - Imagenes")]
        public Image ImgDeshabilitado
        {
            get { return _deshab; }
            set { Set(ref _deshab, value); }
        }

        [Category("VOLAR - Imagenes")]
        public Image Icono
        {
            get { return _icono; }
            set { Set(ref _icono, value); }
        }

        [Category("VOLAR - Imagenes")]
        public Image IconoHover
        {
            get { return _iconoHover; }
            set { Set(ref _iconoHover, value); }
        }

        // =====================================================
        // 6. PROPIEDADES: COLORES
        // =====================================================

        [Category("VOLAR - Colores")]
        public Color ColorBase
        {
            get { return _colorBase; }
            set { _colorBase = value; Invalidate(); }
        }

        [Category("VOLAR - Colores")]
        public Color ColorHover
        {
            get { return _colorHover; }
            set { _colorHover = value; Invalidate(); }
        }

        [Category("VOLAR - Colores")]
        public Color ColorPulsado
        {
            get { return _colorPulsado; }
            set { _colorPulsado = value; Invalidate(); }
        }

        [Category("VOLAR - Colores")]
        public Color ColorBorde
        {
            get { return _colorBorde; }
            set { _colorBorde = value; Invalidate(); }
        }

        [Category("VOLAR - Colores")]
        public Color ColorTexto
        {
            get { return _colorTexto; }
            set
            {
                _colorTexto = value;
                ForeColor = value;
                Invalidate();
            }
        }

        [Category("VOLAR - Colores")]
        public Color ColorDeshabilitado
        {
            get { return _colorDeshabilitado; }
            set { _colorDeshabilitado = value; Invalidate(); }
        }

        [Category("VOLAR - Colores")]
        public Color ColorTextoDeshabilitado
        {
            get { return _colorTextoDeshabilitado; }
            set { _colorTextoDeshabilitado = value; Invalidate(); }
        }

        [Category("VOLAR - Colores")]
        public Color ColorFocus
        {
            get { return _colorFocus; }
            set { _colorFocus = value; Invalidate(); }
        }

        // =====================================================
        // 7. PROPIEDADES: APARIENCIA
        // =====================================================

        [Category("VOLAR - Apariencia")]
        public int RadioBorde
        {
            get { return _radioBorde; }
            set
            {
                _radioBorde = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("VOLAR - Apariencia")]
        public int Esquina
        {
            get { return _esquina; }
            set
            {
                _esquina = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("VOLAR - Apariencia")]
        public int GrosorBorde
        {
            get { return _grosorBorde; }
            set
            {
                _grosorBorde = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("VOLAR - Apariencia")]
        public bool Sombra
        {
            get { return _sombra; }
            set { _sombra = value; Invalidate(); }
        }

        [Category("VOLAR - Apariencia")]
        public bool MostrarFocus
        {
            get { return _mostrarFocus; }
            set { _mostrarFocus = value; Invalidate(); }
        }

        // =====================================================
        // 8. PROPIEDADES: ICONOS
        // =====================================================

        [Category("VOLAR - Iconos")]
        public int TamanoIcono
        {
            get { return _tamanoIcono; }
            set
            {
                _tamanoIcono = Math.Max(1, value);
                Invalidate();
            }
        }

        [Category("VOLAR - Iconos")]
        public int SeparacionIcono
        {
            get { return _separacionIcono; }
            set
            {
                _separacionIcono = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("VOLAR - Iconos")]
        public int MargenHorizontal
        {
            get { return _margenHorizontal; }
            set
            {
                _margenHorizontal = Math.Max(0, value);
                Invalidate();
            }
        }

        // =====================================================
        // 9. PROPIEDADES: ANIMACION
        // =====================================================

        [Category("VOLAR - Animacion")]
        public int DuracionAnimacion
        {
            get { return _duracionAnimacion; }
            set { _duracionAnimacion = Math.Max(1, value); }
        }

        // =====================================================
        // 10. CONSTRUCTOR
        // =====================================================

        public BotonImagen()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            UseVisualStyleBackColor = false;

            Cursor = Cursors.Hand;

            Font = new Font(
                "Segoe UI",
                10f,
                FontStyle.Regular
            );

            ForeColor = _colorTexto;
            BackColor = _colorBase;

            Size = new Size(140, 38);

            TabStop = true;

            _timer = new Timer();
            _timer.Interval = 15;
            _timer.Tick += Animar;
        }

        // =====================================================
        // 11. METODO GENERICO PARA ACTUALIZAR PROPIEDADES
        // =====================================================

        private void Set<T>(ref T campo, T valor)
        {
            campo = valor;
            Invalidate();
        }

        // =====================================================
        // 12. CARGA DE RECURSOS
        // =====================================================

        public void CargarEstilo(string prefijo)
        {
            ImgNormal = Recurso(prefijo);
            ImgHover = Recurso(prefijo + "_hover");
            ImgPulsado = Recurso(prefijo + "_pulsado");

            ImgDeshabilitado =
                Recurso(prefijo + "_deshabilitado")
                ?? Recurso("boton_deshabilitado");
        }

        private static Image Recurso(string nombre)
        {
            return Properties.Resources.ResourceManager
                .GetObject(nombre) as Image;
        }

        // =====================================================
        // 13. ESTILOS VOLAR
        // =====================================================

        private void PrepararEstilo()
        {
            Font = new System.Drawing.Font(
                "Segoe UI",
                10f,
                System.Drawing.FontStyle.Bold
            );

            DuracionAnimacion = 140;

            RadioBorde = 8;
            GrosorBorde = 0;

            Sombra = false;
            MostrarFocus = true;

            TamanoIcono = 20;
            SeparacionIcono = 10;
            MargenHorizontal = 12;

            ColorFocus = Color.FromArgb(255, 160, 64);
        }

        // NARANJA: ACCION PRINCIPAL

        public void EstiloPrimario()
        {
            PrepararEstilo();

            ColorBase = Color.FromArgb(255, 138, 31);
            ColorHover = Color.FromArgb(255, 160, 64);
            ColorPulsado = Color.FromArgb(220, 110, 10);

            ColorBorde = Color.FromArgb(255, 138, 31);
            ColorTexto = Color.FromArgb(11, 20, 34);

            GrosorBorde = 0;
        }

        // CONTORNO NARANJA: ACCION SECUNDARIA

        public void EstiloSecundario()
        {
            PrepararEstilo();

            ColorBase = Color.FromArgb(17, 29, 48);
            ColorHover = Color.FromArgb(38, 51, 69);
            ColorPulsado = Color.FromArgb(220, 110, 10);

            ColorBorde = Color.FromArgb(255, 138, 31);
            ColorTexto = Color.FromArgb(255, 160, 64);

            GrosorBorde = 2;
        }

        // ROJO: ACCION DESTRUCTIVA

        public void EstiloPeligro()
        {
            PrepararEstilo();

            ColorBase = Color.FromArgb(255, 77, 79);
            ColorHover = Color.FromArgb(255, 105, 107);
            ColorPulsado = Color.FromArgb(205, 45, 50);

            ColorBorde = Color.FromArgb(255, 77, 79);
            ColorTexto = Color.White;

            GrosorBorde = 0;
        }

        // OSCURO: CONTROLES SOBRE SUPERFICIES

        public void EstiloOscuro()
        {
            PrepararEstilo();

            ColorBase = Color.FromArgb(22, 36, 58);
            ColorHover = Color.FromArgb(35, 53, 78);
            ColorPulsado = Color.FromArgb(11, 20, 34);

            ColorBorde = Color.FromArgb(30, 45, 68);
            ColorTexto = Color.FromArgb(225, 230, 238);

            GrosorBorde = 1;
        }

        // =====================================================
        // 14. EVENTOS DEL RATON
        // =====================================================

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            _encima = true;
            ActualizarObjetivos();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            _encima = false;
            _abajo = false;

            ActualizarObjetivos();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left && Enabled)
            {
                _abajo = true;
                ActualizarObjetivos();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            _abajo = false;

            _encima = ClientRectangle.Contains(
                PointToClient(Cursor.Position)
            );

            ActualizarObjetivos();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled)
            {
                _abajo = false;
                _hoverActual = 0;
                _pulsadoActual = 0;
            }

            ActualizarObjetivos();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        // =====================================================
        // 15. MOTOR DE ANIMACION
        // =====================================================

        private void ActualizarObjetivos()
        {
            _hoverObjetivo =
                Enabled && _encima && !_abajo ? 1f : 0f;

            _pulsadoObjetivo =
                Enabled && _abajo ? 1f : 0f;

            if (!_timer.Enabled)
                _timer.Start();

            Invalidate();
        }

        private static float Mover(
            float actual,
            float objetivo,
            float paso)
        {
            if (actual < objetivo)
                return Math.Min(actual + paso, objetivo);

            if (actual > objetivo)
                return Math.Max(actual - paso, objetivo);

            return actual;
        }

        private void Animar(object sender, EventArgs e)
        {
            float paso = 15f / _duracionAnimacion;

            _hoverActual = Mover(
                _hoverActual,
                _hoverObjetivo,
                paso
            );

            _pulsadoActual = Mover(
                _pulsadoActual,
                _pulsadoObjetivo,
                paso
            );

            Invalidate();

            if (_hoverActual == _hoverObjetivo &&
                _pulsadoActual == _pulsadoObjetivo)
            {
                _timer.Stop();
            }
        }

        // =====================================================
        // 16. DIBUJO PRINCIPAL
        // =====================================================

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            g.Clear(
                Parent != null ? Parent.BackColor : BackColor
            );

            Rectangle rect = ClientRectangle;

            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            using (GraphicsPath path = CrearRuta(
                rect,
                _radioBorde))
            {
                // RECORTE REDONDEADO

                GraphicsState estado = g.Save();
                g.SetClip(path);

                // FONDO

                if (!Enabled && _deshab != null)
                {
                    DibujarImagen(g, _deshab, rect, 1f);
                }
                else
                {
                    if (_normal != null)
                    {
                        DibujarImagen(g, _normal, rect, 1f);
                    }
                    else
                    {
                        using (SolidBrush brush =
                            new SolidBrush(_colorBase))
                        {
                            g.FillRectangle(brush, rect);
                        }
                    }

                    // TRANSICION HOVER

                    if (Enabled && _hoverActual > 0)
                    {
                        if (_hover != null)
                        {
                            DibujarImagen(
                                g, _hover, rect, _hoverActual);
                        }
                        else
                        {
                            using (SolidBrush brush = new SolidBrush(
                                Color.FromArgb(
                                    (int)(255 * _hoverActual),
                                    _colorHover)))
                            {
                                g.FillRectangle(brush, rect);
                            }
                        }
                    }

                    // TRANSICION PULSADO

                    if (Enabled && _pulsadoActual > 0)
                    {
                        if (_pulsado != null)
                        {
                            DibujarImagen(
                                g, _pulsado, rect, _pulsadoActual);
                        }
                        else
                        {
                            using (SolidBrush brush = new SolidBrush(
                                Color.FromArgb(
                                    (int)(255 * _pulsadoActual),
                                    _colorPulsado)))
                            {
                                g.FillRectangle(brush, rect);
                            }
                        }
                    }

                    // COLOR DESHABILITADO

                    if (!Enabled)
                    {
                        using (SolidBrush brush = new SolidBrush(
                            _colorDeshabilitado))
                        {
                            g.FillRectangle(brush, rect);
                        }
                    }
                }

                g.Restore(estado);

                // SOMBRA

                if (_sombra && Enabled)
                    DibujarSombra(g, rect);

                // BORDE

                if (_grosorBorde > 0)
                {
                    using (Pen pen = new Pen(
                        _colorBorde,
                        _grosorBorde))
                    {
                        pen.Alignment = PenAlignment.Inset;
                        g.DrawPath(pen, path);
                    }
                }

                // ICONO Y TEXTO

                DibujarContenido(g, rect);

                // FOCUS

                if (_mostrarFocus && Focused && ShowFocusCues)
                    DibujarFocus(g, rect);
            }
        }

        // =====================================================
        // 17. DIBUJO DE IMAGENES CON OPACIDAD
        // =====================================================

        private void DibujarImagen(
            Graphics g,
            Image img,
            Rectangle rect,
            float opacidad)
        {
            if (img == null || opacidad <= 0)
                return;

            if (opacidad >= 1)
            {
                NuevePartes(g, img, rect, _esquina, 1f);
                return;
            }

            NuevePartes(g, img, rect, _esquina, opacidad);
        }

        // =====================================================
        // 18. ICONO Y TEXTO
        // =====================================================

        private void DibujarContenido(
            Graphics g,
            Rectangle rect)
        {
            Image ico = _encima && _iconoHover != null
                ? _iconoHover
                : _icono;

            Rectangle areaTexto = rect;

            if (ico != null)
            {
                float escala = Math.Min(
                    (float)_tamanoIcono / ico.Width,
                    (float)_tamanoIcono / ico.Height
                );

                int ancho = Math.Max(
                    1, (int)(ico.Width * escala));

                int alto = Math.Max(
                    1, (int)(ico.Height * escala));

                int x = rect.Left + _margenHorizontal;
                int y = rect.Top + (rect.Height - alto) / 2;

                if (!Enabled)
                {
                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(new ColorMatrix
                        {
                            Matrix33 = 0.55f
                        });

                        g.DrawImage(
                            ico,
                            new Rectangle(x, y, ancho, alto),
                            0, 0,
                            ico.Width, ico.Height,
                            GraphicsUnit.Pixel,
                            ia
                        );
                    }
                }
                else
                {
                    g.DrawImage(
                        ico,
                        new Rectangle(x, y, ancho, alto)
                    );
                }

                areaTexto = new Rectangle(
                    x + ancho + _separacionIcono,
                    rect.Top,
                    Math.Max(
                        0,
                        rect.Right -
                        (x + ancho + _separacionIcono) -
                        _margenHorizontal
                    ),
                    rect.Height
                );
            }

            Color color = Enabled
                ? _colorTexto
                : _colorTextoDeshabilitado;

            TextFormatFlags flags =
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix;

            if (ico != null)
                flags |= TextFormatFlags.Left;
            else
                flags |= TextFormatFlags.HorizontalCenter;

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                areaTexto,
                color,
                flags
            );
        }

        // =====================================================
        // 19. BORDES REDONDEADOS
        // =====================================================

        private static GraphicsPath CrearRuta(
            Rectangle rect,
            int radio)
        {
            GraphicsPath path = new GraphicsPath();

            radio = Math.Max(
                0,
                Math.Min(
                    radio,
                    Math.Min(rect.Width, rect.Height) / 2
                )
            );

            if (radio == 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            int d = radio * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);

            path.CloseFigure();

            return path;
        }

        // =====================================================
        // 20. SOMBRAS
        // =====================================================

        private void DibujarSombra(
            Graphics g,
            Rectangle rect)
        {
            for (int i = 3; i >= 1; i--)
            {
                Rectangle sombra = new Rectangle(
                    rect.X,
                    rect.Y + i,
                    rect.Width,
                    rect.Height
                );

                using (GraphicsPath path = CrearRuta(
                    sombra,
                    _radioBorde))
                using (SolidBrush brush = new SolidBrush(
                    Color.FromArgb(12, Color.Black)))
                {
                    g.FillPath(brush, path);
                }
            }
        }

        // =====================================================
        // 21. INDICADOR DE FOCO
        // =====================================================

        private void DibujarFocus(
            Graphics g,
            Rectangle rect)
        {
            Rectangle interior = Rectangle.Inflate(
                rect,
                -4,
                -4
            );

            if (interior.Width <= 0 || interior.Height <= 0)
                return;

            using (GraphicsPath path = CrearRuta(
                interior,
                Math.Max(0, _radioBorde - 3)))
            using (Pen pen = new Pen(_colorFocus, 1))
            {
                pen.DashStyle = DashStyle.Dot;
                g.DrawPath(pen, path);
            }
        }

        // =====================================================
        // 22. NINE-SLICE
        // =====================================================

        private static void NuevePartes(
            Graphics g,
            Image img,
            Rectangle d,
            int c,
            float opacidad)
        {
            int w = img.Width;
            int h = img.Height;

            c = Math.Max(
                0,
                Math.Min(
                    c,
                    Math.Min(
                        Math.Min(d.Width, d.Height) / 2,
                        Math.Min(w, h) / 2
                    )
                )
            );

            int[] sx = { 0, c, w - c, w };
            int[] sy = { 0, c, h - c, h };

            int[] dx = {
                d.X,
                d.X + c,
                d.Right - c,
                d.Right
            };

            int[] dy = {
                d.Y,
                d.Y + c,
                d.Bottom - c,
                d.Bottom
            };

            using (ImageAttributes ia = new ImageAttributes())
            {
                ColorMatrix matrix = new ColorMatrix();
                matrix.Matrix33 = opacidad;

                ia.SetColorMatrix(matrix);
                ia.SetWrapMode(WrapMode.TileFlipXY);

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        int wd = dx[i + 1] - dx[i];
                        int hd = dy[j + 1] - dy[j];

                        int ws = sx[i + 1] - sx[i];
                        int hs = sy[j + 1] - sy[j];

                        if (wd <= 0 || hd <= 0 ||
                            ws <= 0 || hs <= 0)
                            continue;

                        g.DrawImage(
                            img,
                            new Rectangle(
                                dx[i],
                                dy[j],
                                wd,
                                hd
                            ),
                            sx[i],
                            sy[j],
                            ws,
                            hs,
                            GraphicsUnit.Pixel,
                            ia
                        );
                    }
                }
            }
        }

        // =====================================================
        // 23. LIBERACION DE RECURSOS
        // =====================================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Stop();
                _timer.Tick -= Animar;
                _timer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
