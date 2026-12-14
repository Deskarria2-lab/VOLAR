using FlightLib; // Importa la clase compartida que abre la base de datos SQLite.
using FlightLib.Base_de_Datos; // Importa los modelos y el repositorio de usuarios.
using System; // Importa los tipos base y las excepciones del formulario.
using System.Drawing; // Importa las clases de tamaño, posición, fuente y color.
using System.Net.Mail; // Importa la validación de direcciones de correo.
using System.Windows.Forms; // Importa los controles y ventanas de Windows Forms.

namespace Pruebas_GUI_Volar // Declara el espacio de nombres propio del proyecto de pruebas.
{
    public sealed class LoginForm : Form // Define la ventana de inicio de sesión adaptada.
    {
        private readonly Panel loginPanel = new Panel(); // Agrupa los controles principales del acceso.
        private readonly PictureBox logoPictureBox = new PictureBox(); // Muestra el logotipo que ya pertenece al proyecto de pruebas.
        private readonly Label titleLabel = new Label(); // Muestra el título del formulario.
        private readonly Label subtitleLabel = new Label(); // Muestra la descripción del acceso.
        private readonly Label demoCredentialsLabel = new Label(); // Indica las credenciales de demostración disponibles.
        private readonly Label loginIdentifierLabel = new Label(); // Describe el campo de correo o nombre de usuario.
        private readonly TextBox loginIdentifierTextBox = new TextBox(); // Recibe el correo o nombre de usuario.
        private readonly Label passwordLabel = new Label(); // Describe el campo de contraseña.
        private readonly TextBox passwordTextBox = new TextBox(); // Recibe la contraseña de forma oculta.
        private readonly Button submitButton = new Button(); // Ejecuta el inicio de sesión o el registro.
        private readonly LinkLabel accountModeLink = new LinkLabel(); // Alterna entre el inicio de sesión y el registro.
        private readonly Button fullScreenButton = new Button(); // Alterna entre ventana normal y pantalla completa.
        private DataBase database; // Conserva la conexión SQLite abierta para esta ventana.
        private UserRepository userRepository; // Conserva el repositorio que consulta y guarda usuarios.
        private bool databaseReady; // Indica si la base de datos y la cuenta de demostración están disponibles.
        private bool registrationMode; // Indica si el formulario está creando una cuenta nueva.
        private bool fullScreenMode; // Indica si la ventana está en pantalla completa.
        private Rectangle windowedBounds; // Conserva los límites de la ventana antes de pantalla completa.
        private System.Windows.Forms.FormBorderStyle windowedBorderStyle; // Conserva el borde antes de pantalla completa.

        public LoginForm() // Construye e inicializa la ventana de acceso.
        {
            InitializeComponent(); // Crea y configura todos los controles de la ventana.
            InitializeDatabase(); // Abre SQLite y prepara el usuario de demostración.
            FormClosed += LoginForm_FormClosed; // Cierra la conexión cuando se cierra la ventana.
        }

        private void InitializeComponent() // Configura la ventana y sus controles.
        {
            SuspendLayout(); // Suspende el diseño mientras se configuran los controles.
            Text = "Pruebas GUI VOLAR - Login"; // Asigna un título único a la ventana.
            ClientSize = new Size(960, 720); // Establece el tamaño inicial de la ventana.
            MinimumSize = new Size(880, 660); // Evita que la ventana se reduzca hasta ocultar controles.
            StartPosition = FormStartPosition.CenterScreen; // Centra la ventana al iniciar.
            BackColor = Color.FromArgb(10, 20, 40); // Usa el fondo azul oscuro del formulario original.
            Font = new Font("Segoe UI", 9F, FontStyle.Regular); // Usa una fuente disponible en Windows.
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable; // Mantiene los controles de ventana estándar.
            MaximizeBox = true; // Permite maximizar la ventana de forma estándar.
            MinimizeBox = true; // Permite minimizar la ventana de forma estándar.
            loginPanel.Size = new Size(420, 560); // Establece el tamaño de la tarjeta de acceso.
            loginPanel.BackColor = Color.FromArgb(23, 38, 59); // Usa el color de panel del formulario original.
            loginPanel.BorderStyle = BorderStyle.FixedSingle; // Separa visualmente la tarjeta del fondo.
            logoPictureBox.Image = Properties.Resources.avion_40; // Reutiliza el recurso disponible en Pruebas_GUI_Volar.
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom; // Ajusta el logotipo sin deformarlo.
            logoPictureBox.Location = new Point(162, 20); // Coloca el logotipo en la parte superior de la tarjeta.
            logoPictureBox.Size = new Size(96, 96); // Define el área visible para el logotipo.
            logoPictureBox.TabStop = false; // Evita que el logotipo reciba el foco del teclado.
            ConfigureLabel(titleLabel, "VOLAR", new Point(20, 120), new Size(380, 42), 25F, FontStyle.Bold); // Configura el título principal.
            titleLabel.ForeColor = Color.FromArgb(66, 185, 245); // Destaca el nombre de la marca con el cian corporativo.
            titleLabel.TextAlign = ContentAlignment.MiddleCenter; // Centra el título dentro de la tarjeta.
            ConfigureLabel(subtitleLabel, "Flight plan simulator", new Point(20, 164), new Size(380, 28), 11F, FontStyle.Regular); // Configura el subtítulo.
            subtitleLabel.ForeColor = Color.FromArgb(174, 190, 207); // Usa un tono secundario suave para el subtítulo.
            subtitleLabel.TextAlign = ContentAlignment.MiddleCenter; // Centra el subtítulo debajo del título.
            ConfigureLabel(demoCredentialsLabel, "Demo credentials: admin / admin", new Point(20, 194), new Size(380, 24), 9F, FontStyle.Bold); // Muestra el acceso de demostración.
            demoCredentialsLabel.ForeColor = Color.FromArgb(255, 190, 90); // Destaca que las credenciales son de demostración.
            demoCredentialsLabel.TextAlign = ContentAlignment.MiddleCenter; // Centra la indicación de credenciales.
            ConfigureLabel(loginIdentifierLabel, "Email or username", new Point(40, 232), new Size(340, 24), 10F, FontStyle.Regular); // Configura la etiqueta del identificador.
            ConfigureTextBox(loginIdentifierTextBox, new Point(40, 258), new Size(340, 34), false); // Configura el campo de correo o usuario.
            loginIdentifierTextBox.TabIndex = 0; // Establece el primer control de entrada del teclado.
            ConfigureLabel(passwordLabel, "Password", new Point(40, 310), new Size(340, 24), 10F, FontStyle.Regular); // Configura la etiqueta de contraseña.
            ConfigureTextBox(passwordTextBox, new Point(40, 336), new Size(340, 34), true); // Configura el campo de contraseña oculta.
            passwordTextBox.TabIndex = 1; // Establece el segundo control de entrada del teclado.
            submitButton.Text = "Sign in"; // Asigna el texto inicial del botón de acceso.
            submitButton.Location = new Point(40, 398); // Coloca el botón debajo de los campos.
            submitButton.Size = new Size(340, 46); // Define un área cómoda para hacer clic.
            submitButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold); // Refuerza visualmente la acción principal.
            submitButton.BackColor = Color.FromArgb(66, 185, 245); // Usa el color del botón original.
            submitButton.ForeColor = Color.White; // Mantiene contraste entre el texto y el botón.
            submitButton.FlatStyle = FlatStyle.Flat; // Elimina el borde tridimensional predeterminado.
            submitButton.FlatAppearance.BorderSize = 0; // Quita el borde plano del botón.
            submitButton.UseVisualStyleBackColor = false; // Conserva el color configurado del botón.
            submitButton.Click += SubmitButton_Click; // Conecta el botón con la autenticación.
            accountModeLink.Text = "New user? Create an account"; // Explica cómo cambiar al modo de registro.
            accountModeLink.Location = new Point(40, 460); // Coloca el enlace bajo el botón principal.
            accountModeLink.Size = new Size(340, 30); // Define el área del enlace.
            accountModeLink.LinkColor = Color.FromArgb(255, 128, 0); // Usa el color naranja del enlace original.
            accountModeLink.ActiveLinkColor = Color.FromArgb(255, 170, 60); // Aclara el enlace mientras se pulsa.
            accountModeLink.TextAlign = ContentAlignment.MiddleCenter; // Centra el enlace dentro de la tarjeta.
            accountModeLink.LinkClicked += AccountModeLink_LinkClicked; // Conecta el enlace con el cambio de modo.
            loginPanel.Controls.AddRange(new Control[] { logoPictureBox, titleLabel, subtitleLabel, demoCredentialsLabel, loginIdentifierLabel, loginIdentifierTextBox, passwordLabel, passwordTextBox, submitButton, accountModeLink }); // Añade los controles a la tarjeta.
            fullScreenButton.Text = "Full screen"; // Asigna el texto inicial del botón de pantalla completa.
            fullScreenButton.Size = new Size(110, 34); // Define el tamaño del botón de pantalla completa.
            fullScreenButton.Location = new Point(ClientSize.Width - 126, 12); // Coloca el botón junto a la esquina superior derecha.
            fullScreenButton.Anchor = AnchorStyles.Top | AnchorStyles.Right; // Mantiene el botón en la esquina al cambiar el tamaño.
            fullScreenButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold); // Mantiene la tipografía del botón acorde con el tema.
            fullScreenButton.BackColor = Color.FromArgb(23, 38, 59); // Integra el botón con el panel oscuro de la interfaz.
            fullScreenButton.ForeColor = Color.FromArgb(234, 241, 248); // Conserva una etiqueta de alto contraste.
            fullScreenButton.FlatStyle = FlatStyle.Flat; // Elimina el aspecto clásico en relieve del botón.
            fullScreenButton.FlatAppearance.BorderColor = Color.FromArgb(66, 185, 245); // Marca el contorno con el cian corporativo.
            fullScreenButton.FlatAppearance.BorderSize = 1; // Mantiene un borde fino alrededor del botón.
            fullScreenButton.UseVisualStyleBackColor = false; // Respeta los colores configurados para el botón.
            fullScreenButton.Click += FullScreenButton_Click; // Conecta el botón con el cambio de ventana.
            Controls.Add(loginPanel); // Añade la tarjeta de acceso a la ventana.
            Controls.Add(fullScreenButton); // Añade el control de pantalla completa a la ventana.
            Resize += LoginForm_Resize; // Centra la tarjeta cada vez que cambia el tamaño.
            CenterLoginPanel(); // Centra la tarjeta en el tamaño inicial.
            ResumeLayout(false); // Reactiva el diseño después de configurar todos los controles.
        }

        private static void ConfigureLabel(Label label, string text, Point location, Size size, float fontSize, FontStyle fontStyle) // Aplica la configuración común de las etiquetas.
        {
            label.Text = text; // Asigna el texto visible de la etiqueta.
            label.Location = location; // Asigna la posición de la etiqueta.
            label.Size = size; // Asigna el tamaño de la etiqueta.
            label.Font = new Font("Segoe UI", fontSize, fontStyle); // Asigna una fuente presente en Windows.
            label.ForeColor = Color.FromArgb(234, 241, 248); // Usa el color de texto claro del formulario original.
            label.AutoSize = false; // Mantiene el tamaño definido por el diseño.
            label.TextAlign = ContentAlignment.MiddleLeft; // Alinea el texto a la izquierda por defecto.
        }

        private static void ConfigureTextBox(TextBox textBox, Point location, Size size, bool hideText) // Aplica la configuración común de los campos de entrada.
        {
            textBox.Location = location; // Asigna la posición del campo.
            textBox.Size = size; // Asigna el tamaño del campo.
            textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular); // Usa una fuente legible para las credenciales.
            textBox.BackColor = Color.FromArgb(12, 25, 45); // Armoniza el interior del campo con el fondo oscuro.
            textBox.ForeColor = Color.FromArgb(234, 241, 248); // Mantiene el texto introducido legible sobre el fondo.
            textBox.BorderStyle = BorderStyle.FixedSingle; // Mantiene un borde sencillo y visible.
            textBox.MaxLength = 256; // Limita la entrada para evitar valores excesivamente largos.
            textBox.UseSystemPasswordChar = hideText; // Oculta el texto solo para el campo de contraseña.
        }

        private void InitializeDatabase() // Inicializa SQLite y prepara las credenciales de demostración.
        {
            try // Captura los errores de proveedor o de acceso al archivo SQLite.
            {
                database = new DataBase(); // Crea la conexión compartida con SQLite.
                database.Iniciar(); // Abre la base de datos y crea la tabla users si falta.
                userRepository = new UserRepository(database); // Conecta el formulario con el repositorio de usuarios.
                EnsureDefaultAdmin(); // Crea admin/admin solo si todavía no existe una cuenta admin.
                databaseReady = true; // Habilita la autenticación después de completar la inicialización.
            }
            catch (Exception exception) // Convierte los errores de inicialización en un mensaje visible.
            {
                if (database != null) // Comprueba si se llegó a crear el objeto de base de datos.
                {
                    try // Intenta liberar una conexión abierta parcialmente.
                    {
                        database.Cerrar(); // Cierra la conexión si SQLite llegó a abrirla.
                    }
                    catch // Evita que un error secundario de limpieza oculte el error original.
                    {
                    }
                }

                databaseReady = false; // Mantiene deshabilitado el acceso si SQLite no está disponible.
                submitButton.Enabled = false; // Evita enviar credenciales sin base de datos.
                accountModeLink.Enabled = false; // Evita intentar crear cuentas sin base de datos.
                MessageBox.Show("The SQLite database could not be initialized. " + exception.Message, "SQLite error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Explica por qué el acceso no está disponible.
            }
        }

        private void EnsureDefaultAdmin() // Garantiza que una base nueva tenga una cuenta de demostración.
        {
            User existingAdmin = userRepository.GetByLogin("admin"); // Busca admin tanto por nombre como por correo.
            if (existingAdmin != null) // Comprueba si la cuenta ya existe para no sobrescribir sus datos.
            {
                return; // Conserva cualquier cuenta admin existente.
            }

            User defaultAdmin = new User // Construye la cuenta local de demostración.
            {
                Email = "admin@volar.local", // Asigna un correo local único a la cuenta.
                Username = "admin", // Asigna el nombre de usuario que se solicitará al iniciar sesión.
                Password = "admin", // Guarda la contraseña de demostración solicitada.
                Hash = string.Empty, // Conserva el formato de la tabla aunque este proyecto use la contraseña existente.
                Salt = string.Empty // Conserva el formato de la tabla aunque este proyecto use la contraseña existente.
            };
            userRepository.AddUsers(defaultAdmin); // Persiste la cuenta admin/admin en el archivo SQLite local.
        }

        private void SubmitButton_Click(object sender, EventArgs e) // Atiende el inicio de sesión y el registro de usuarios.
        {
            if (!databaseReady || userRepository == null) // Impide operaciones cuando SQLite no se inicializó.
            {
                return; // Mantiene la ventana abierta sin provocar otra excepción.
            }

            string loginIdentifier = loginIdentifierTextBox.Text.Trim(); // Obtiene el correo o nombre de usuario sin espacios externos.
            string password = passwordTextBox.Text; // Obtiene la contraseña respetando los espacios introducidos.
            if (string.IsNullOrWhiteSpace(loginIdentifier)) // Comprueba que se haya indicado un usuario.
            {
                MessageBox.Show("Enter an email or username.", "Missing user", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Solicita el identificador que falta.
                loginIdentifierTextBox.Focus(); // Devuelve el foco al campo del usuario.
                return; // Detiene el envío hasta que exista un identificador.
            }

            if (string.IsNullOrEmpty(password)) // Comprueba que se haya indicado una contraseña.
            {
                MessageBox.Show("Enter a password.", "Missing password", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Solicita la contraseña que falta.
                passwordTextBox.Focus(); // Devuelve el foco al campo de contraseña.
                return; // Detiene el envío hasta que exista una contraseña.
            }

            try // Captura errores de consulta o escritura para no terminar la aplicación.
            {
                if (registrationMode) // Comprueba si el usuario eligió crear una cuenta.
                {
                    RegisterAccount(loginIdentifier, password); // Ejecuta el flujo de registro.
                    return; // Evita continuar con el inicio de sesión después del registro.
                }

                SignIn(loginIdentifier, password); // Comprueba las credenciales y abre Options si son válidas.
            }
            catch (Exception exception) // Muestra los errores de SQLite o del flujo de cuenta.
            {
                MessageBox.Show("The login operation failed. " + exception.Message, "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Mantiene el error visible sin cerrar el programa.
            }
        }

        private void SignIn(string loginIdentifier, string password) // Comprueba una cuenta existente.
        {
            User user = userRepository.GetByLogin(loginIdentifier); // Busca la cuenta por correo o nombre de usuario.
            if (user == null) // Comprueba si no existe ninguna cuenta con ese identificador.
            {
                MessageBox.Show("No account matches that email or username.", "Account not found", MessageBoxButtons.OK, MessageBoxIcon.Information); // Informa de que el usuario no existe.
                return; // Mantiene la ventana de acceso abierta.
            }

            if (!string.Equals(user.Password, password, StringComparison.Ordinal)) // Compara la contraseña guardada con la introducida.
            {
                MessageBox.Show("The password is incorrect.", "Invalid password", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Informa de que la contraseña no coincide.
                passwordTextBox.Clear(); // Borra la contraseña incorrecta.
                passwordTextBox.Focus(); // Devuelve el foco al campo de contraseña.
                return; // Impide el acceso con una contraseña incorrecta.
            }

            OpenOptions(user.Email); // Abre el menú y le entrega el correo de la cuenta autenticada.
        }

        private void RegisterAccount(string email, string password) // Crea una cuenta nueva con los datos validados.
        {
            if (!IsValidEmail(email)) // Comprueba que el modo de registro reciba un correo válido.
            {
                MessageBox.Show("Enter a valid email address to create an account.", "Invalid email", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Explica el formato requerido.
                loginIdentifierTextBox.Focus(); // Devuelve el foco al campo de correo.
                return; // Evita guardar una cuenta con un correo inválido.
            }

            if (userRepository.GetByLogin(email) != null) // Comprueba que el correo no esté asociado a otra cuenta.
            {
                MessageBox.Show("An account already uses that email or username.", "Account exists", MessageBoxButtons.OK, MessageBoxIcon.Information); // Informa de la cuenta duplicada.
                return; // Evita una inserción que violaría la clave primaria.
            }

            User newUser = new User // Construye la cuenta nueva con el formato compartido.
            {
                Email = email, // Guarda el correo introducido.
                Username = email, // Usa el correo como nombre de usuario, igual que el formulario original.
                Password = password, // Guarda la contraseña conforme al repositorio existente.
                Hash = string.Empty, // Mantiene vacía la columna hash usada por el esquema actual.
                Salt = string.Empty // Mantiene vacía la columna salt usada por el esquema actual.
            };
            userRepository.AddUsers(newUser); // Guarda la cuenta mediante parámetros SQLite.
            MessageBox.Show("Account created. You can now sign in.", "Account created", MessageBoxButtons.OK, MessageBoxIcon.Information); // Confirma que el registro terminó.
            SetRegistrationMode(false); // Vuelve al modo de inicio de sesión.
            loginIdentifierTextBox.Text = email; // Deja el correo nuevo listo para iniciar sesión.
            passwordTextBox.Clear(); // Solicita la contraseña de nuevo para el acceso.
        }

        private static bool IsValidEmail(string email) // Comprueba que la dirección tenga un formato de correo aceptable.
        {
            try // Captura los errores de formato producidos por MailAddress.
            {
                MailAddress address = new MailAddress(email); // Analiza el texto como una dirección de correo.
                return string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase); // Acepta solo la dirección sin nombre visible adicional.
            }
            catch (FormatException) // Captura direcciones que no cumplen el formato.
            {
                return false; // Informa al registro de que el correo no es válido.
            }
            catch (ArgumentException) // Captura entradas vacías o argumentos que no puede analizar MailAddress.
            {
                return false; // Informa al registro de que el correo no es válido.
            }
        }

        private void SetRegistrationMode(bool enabled) // Actualiza textos y controles entre acceso y registro.
        {
            registrationMode = enabled; // Guarda el modo activo para el botón principal.
            titleLabel.Text = enabled ? "Create account" : "VOLAR"; // Actualiza el título según el modo.
            subtitleLabel.Text = enabled ? "Register with your email address" : "Flight plan simulator"; // Actualiza la descripción según el modo.
            demoCredentialsLabel.Visible = !enabled; // Oculta las credenciales de demostración durante el registro.
            submitButton.Text = enabled ? "Create account" : "Sign in"; // Actualiza la acción del botón.
            accountModeLink.Text = enabled ? "Back to sign in" : "New user? Create an account"; // Actualiza el enlace de alternancia.
            passwordTextBox.Clear(); // Borra la contraseña al cambiar de modo.
        }

        private void AccountModeLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) // Alterna entre acceso y registro.
        {
            SetRegistrationMode(!registrationMode); // Cambia al modo contrario al actual.
        }

        private void OpenOptions(string emailUsuarioActual) // Abre el menú de opciones asociado a la cuenta autenticada.
        {
            Options optionsForm = new Options(emailUsuarioActual); // Crea el menú con el correo propietario de la simulación.
            optionsForm.FormClosed += delegate { Close(); }; // Cierra esta ventana cuando el usuario cierre Options.
            optionsForm.Show(); // Muestra el menú principal de la aplicación.
            Hide(); // Oculta la ventana de acceso mientras Options está visible.
        }

        private void FullScreenButton_Click(object sender, EventArgs e) // Alterna la ventana entre tamaño normal y pantalla completa.
        {
            if (!fullScreenMode) // Comprueba si la ventana todavía está en modo normal.
            {
                windowedBounds = Bounds; // Guarda la posición y tamaño actuales.
                windowedBorderStyle = FormBorderStyle; // Guarda el borde que debe recuperarse.
                FormBorderStyle = System.Windows.Forms.FormBorderStyle.None; // Quita el borde para pantalla completa.
                WindowState = FormWindowState.Maximized; // Expande la ventana a la pantalla actual.
                fullScreenButton.Text = "Restore"; // Ofrece la acción para volver al tamaño normal.
                fullScreenMode = true; // Registra que la ventana ya está en pantalla completa.
                return; // Evita ejecutar también la rama de restauración.
            }

            WindowState = FormWindowState.Normal; // Restablece el estado normal antes de recuperar los límites.
            FormBorderStyle = windowedBorderStyle; // Restaura el borde anterior.
            Bounds = windowedBounds; // Restaura la posición y tamaño anteriores.
            fullScreenButton.Text = "Full screen"; // Restaura el texto de la acción.
            fullScreenMode = false; // Registra que la ventana ya no está en pantalla completa.
        }

        private void LoginForm_Resize(object sender, EventArgs e) // Mantiene la tarjeta centrada al redimensionar.
        {
            CenterLoginPanel(); // Recalcula la posición de la tarjeta.
        }

        private void CenterLoginPanel() // Centra la tarjeta dentro del área cliente de la ventana.
        {
            loginPanel.Location = new Point(Math.Max(0, (ClientSize.Width - loginPanel.Width) / 2), Math.Max(0, (ClientSize.Height - loginPanel.Height) / 2)); // Coloca la tarjeta en el centro disponible.
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e) // Libera SQLite al cerrar la ventana principal.
        {
            if (!databaseReady || database == null) // Comprueba si se llegó a inicializar una conexión abierta.
            {
                return; // Evita cerrar una conexión que no se creó.
            }

            try // Captura un posible error de cierre sin impedir que la ventana termine.
            {
                database.Cerrar(); // Cierra la conexión SQLite del formulario.
            }
            catch (Exception exception) // Conserva visible un error de limpieza poco habitual.
            {
                MessageBox.Show("The SQLite connection could not be closed. " + exception.Message, "SQLite warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Informa de un problema al liberar la conexión.
            }

            databaseReady = false; // Marca la conexión como cerrada.
        }
    }
}
