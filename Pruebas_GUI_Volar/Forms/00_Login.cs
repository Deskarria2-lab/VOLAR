using FlightLib;
using FlightLib.Base_de_Datos;
using System;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;

namespace Pruebas_GUI_Volar
{
    public sealed class LoginForm : Form
    {
        private readonly Panel loginPanel = new Panel();
        private readonly PictureBox logoPictureBox = new PictureBox();
        private readonly Label titleLabel = new Label();
        private readonly Label subtitleLabel = new Label();
        private readonly Label demoCredentialsLabel = new Label();
        private readonly Label loginIdentifierLabel = new Label();
        private readonly TextBox loginIdentifierTextBox = new TextBox();
        private readonly Label passwordLabel = new Label();
        private readonly TextBox passwordTextBox = new TextBox();
        private readonly Button submitButton = new Button();
        private readonly LinkLabel accountModeLink = new LinkLabel();
        private readonly Button fullScreenButton = new Button();
        private DataBase database;
        private UserRepository userRepository;
        private bool databaseReady;
        private bool registrationMode;
        private bool fullScreenMode;
        private Rectangle windowedBounds;
        private System.Windows.Forms.FormBorderStyle windowedBorderStyle;

        public LoginForm()
        {
            InitializeComponent();
            InitializeDatabase();
            FormClosed += LoginForm_FormClosed;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Pruebas GUI VOLAR - Login";
            ClientSize = new Size(960, 720);
            MinimumSize = new Size(880, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(10, 20, 40);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            loginPanel.Size = new Size(420, 560);
            loginPanel.BackColor = Color.FromArgb(23, 38, 59);
            loginPanel.BorderStyle = BorderStyle.FixedSingle;
            logoPictureBox.Image = Properties.Resources.avion_40;
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoPictureBox.Location = new Point(162, 20);
            logoPictureBox.Size = new Size(96, 96);
            logoPictureBox.TabStop = false;
            ConfigureLabel(titleLabel, "VOLAR", new Point(20, 120), new Size(380, 42), 25F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(66, 185, 245);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            ConfigureLabel(subtitleLabel, "Flight plan simulator", new Point(20, 164), new Size(380, 28), 11F, FontStyle.Regular);
            subtitleLabel.ForeColor = Color.FromArgb(174, 190, 207);
            subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            ConfigureLabel(demoCredentialsLabel, "Demo credentials: admin / admin", new Point(20, 194), new Size(380, 24), 9F, FontStyle.Bold);
            demoCredentialsLabel.ForeColor = Color.FromArgb(255, 190, 90);
            demoCredentialsLabel.TextAlign = ContentAlignment.MiddleCenter;
            ConfigureLabel(loginIdentifierLabel, "Email or username", new Point(40, 232), new Size(340, 24), 10F, FontStyle.Regular);
            ConfigureTextBox(loginIdentifierTextBox, new Point(40, 258), new Size(340, 34), false);
            loginIdentifierTextBox.TabIndex = 0;
            ConfigureLabel(passwordLabel, "Password", new Point(40, 310), new Size(340, 24), 10F, FontStyle.Regular);
            ConfigureTextBox(passwordTextBox, new Point(40, 336), new Size(340, 34), true);
            passwordTextBox.TabIndex = 1;
            submitButton.Text = "Sign in";
            submitButton.Location = new Point(40, 398);
            submitButton.Size = new Size(340, 46);
            submitButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            submitButton.BackColor = Color.FromArgb(66, 185, 245);
            submitButton.ForeColor = Color.White;
            submitButton.FlatStyle = FlatStyle.Flat;
            submitButton.FlatAppearance.BorderSize = 0;
            submitButton.UseVisualStyleBackColor = false;
            submitButton.Click += SubmitButton_Click;
            accountModeLink.Text = "New user? Create an account";
            accountModeLink.Location = new Point(40, 460);
            accountModeLink.Size = new Size(340, 30);
            accountModeLink.LinkColor = Color.FromArgb(255, 128, 0);
            accountModeLink.ActiveLinkColor = Color.FromArgb(255, 170, 60);
            accountModeLink.TextAlign = ContentAlignment.MiddleCenter;
            accountModeLink.LinkClicked += AccountModeLink_LinkClicked;
            loginPanel.Controls.AddRange(new Control[] { logoPictureBox, titleLabel, subtitleLabel, demoCredentialsLabel, loginIdentifierLabel, loginIdentifierTextBox, passwordLabel, passwordTextBox, submitButton, accountModeLink });
            fullScreenButton.Text = "Full screen";
            fullScreenButton.Size = new Size(110, 34);
            fullScreenButton.Location = new Point(ClientSize.Width - 126, 12);
            fullScreenButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fullScreenButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            fullScreenButton.BackColor = Color.FromArgb(23, 38, 59);
            fullScreenButton.ForeColor = Color.FromArgb(234, 241, 248);
            fullScreenButton.FlatStyle = FlatStyle.Flat;
            fullScreenButton.FlatAppearance.BorderColor = Color.FromArgb(66, 185, 245);
            fullScreenButton.FlatAppearance.BorderSize = 1;
            fullScreenButton.UseVisualStyleBackColor = false;
            fullScreenButton.Click += FullScreenButton_Click;
            Controls.Add(loginPanel);
            Controls.Add(fullScreenButton);
            Resize += LoginForm_Resize;
            CenterLoginPanel();
            ResumeLayout(false);
        }

        private static void ConfigureLabel(Label label, string text, Point location, Size size, float fontSize, FontStyle fontStyle)
        {
            label.Text = text;
            label.Location = location;
            label.Size = size;
            label.Font = new Font("Segoe UI", fontSize, fontStyle);
            label.ForeColor = Color.FromArgb(234, 241, 248);
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private static void ConfigureTextBox(TextBox textBox, Point location, Size size, bool hideText)
        {
            textBox.Location = location;
            textBox.Size = size;
            textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            textBox.BackColor = Color.FromArgb(12, 25, 45);
            textBox.ForeColor = Color.FromArgb(234, 241, 248);
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.MaxLength = 256;
            textBox.UseSystemPasswordChar = hideText;
        }

        private void InitializeDatabase()
        {
            try
            {
                database = new DataBase();
                database.Iniciar();
                userRepository = new UserRepository(database);
                EnsureDefaultAdmin();
                databaseReady = true;
            }
            catch (Exception exception)
            {
                if (database != null)
                {
                    try
                    {
                        database.Cerrar();
                    }
                    catch
                    {
                    }
                }

                databaseReady = false;
                submitButton.Enabled = false;
                accountModeLink.Enabled = false;
                MessageBox.Show("The SQLite database could not be initialized. " + exception.Message, "SQLite error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureDefaultAdmin()
        {
            User existingAdmin = userRepository.GetByLogin("admin");
            if (existingAdmin != null)
            {
                return;
            }

            User defaultAdmin = new User
            {
                Email = "admin@volar.local",
                Username = "admin",
                Password = "admin",
                Hash = string.Empty,
                Salt = string.Empty
            };
            userRepository.AddUsers(defaultAdmin);
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (!databaseReady || userRepository == null)
            {
                return;
            }

            string loginIdentifier = loginIdentifierTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            if (string.IsNullOrWhiteSpace(loginIdentifier))
            {
                MessageBox.Show("Enter an email or username.", "Missing user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginIdentifierTextBox.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Enter a password.", "Missing password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            try
            {
                if (registrationMode)
                {
                    RegisterAccount(loginIdentifier, password);
                    return;
                }

                SignIn(loginIdentifier, password);
            }
            catch (Exception exception)
            {
                MessageBox.Show("The login operation failed. " + exception.Message, "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SignIn(string loginIdentifier, string password)
        {
            User user = userRepository.GetByLogin(loginIdentifier);
            if (user == null)
            {
                MessageBox.Show("No account matches that email or username.", "Account not found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!string.Equals(user.Password, password, StringComparison.Ordinal))
            {
                MessageBox.Show("The password is incorrect.", "Invalid password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Clear();
                passwordTextBox.Focus();
                return;
            }

            OpenOptions(user.Email);
        }

        private void RegisterAccount(string email, string password)
        {
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Enter a valid email address to create an account.", "Invalid email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                loginIdentifierTextBox.Focus();
                return;
            }

            if (userRepository.GetByLogin(email) != null)
            {
                MessageBox.Show("An account already uses that email or username.", "Account exists", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            User newUser = new User
            {
                Email = email,
                Username = email,
                Password = password,
                Hash = string.Empty,
                Salt = string.Empty
            };
            userRepository.AddUsers(newUser);
            MessageBox.Show("Account created. You can now sign in.", "Account created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetRegistrationMode(false);
            loginIdentifierTextBox.Text = email;
            passwordTextBox.Clear();
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);
                return string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        private void SetRegistrationMode(bool enabled)
        {
            registrationMode = enabled;
            titleLabel.Text = enabled ? "Create account" : "VOLAR";
            subtitleLabel.Text = enabled ? "Register with your email address" : "Flight plan simulator";
            demoCredentialsLabel.Visible = !enabled;
            submitButton.Text = enabled ? "Create account" : "Sign in";
            accountModeLink.Text = enabled ? "Back to sign in" : "New user? Create an account";
            passwordTextBox.Clear();
        }

        private void AccountModeLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SetRegistrationMode(!registrationMode);
        }

        private void OpenOptions(string emailUsuarioActual)
        {
            Options optionsForm = new Options(emailUsuarioActual);
            optionsForm.FormClosed += delegate { Close(); };
            optionsForm.Show();
            Hide();
        }

        private void FullScreenButton_Click(object sender, EventArgs e)
        {
            if (!fullScreenMode)
            {
                windowedBounds = Bounds;
                windowedBorderStyle = FormBorderStyle;
                FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                fullScreenButton.Text = "Restore";
                fullScreenMode = true;
                return;
            }

            WindowState = FormWindowState.Normal;
            FormBorderStyle = windowedBorderStyle;
            Bounds = windowedBounds;
            fullScreenButton.Text = "Full screen";
            fullScreenMode = false;
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        private void CenterLoginPanel()
        {
            loginPanel.Location = new Point(Math.Max(0, (ClientSize.Width - loginPanel.Width) / 2), Math.Max(0, (ClientSize.Height - loginPanel.Height) / 2));
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!databaseReady || database == null)
            {
                return;
            }

            try
            {
                database.Cerrar();
            }
            catch (Exception exception)
            {
                MessageBox.Show("The SQLite connection could not be closed. " + exception.Message, "SQLite warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            databaseReady = false;
        }
    }
}
