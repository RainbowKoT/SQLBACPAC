using ResiBlood;
using System;
using System.Data.SqlClient;  // или Microsoft.Data.SqlClient
using System.Text;
using System.Windows;

namespace ResiBlood
{
    public partial class MainWindow : Window
    {
        string connectionString = @"Data Source=DESKTOP-I1HF87M; 
                                    Initial Catalog=ResiBlood; 
                                    Integrated Security=True";

        private string currentCaptcha = "";  // Инициализируем пустой строкой

        public MainWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            Random random = new Random();
            StringBuilder captcha = new StringBuilder();

            for (int i = 0; i < 4; i++)
            {
                captcha.Append(chars[random.Next(chars.Length)]);
            }

            currentCaptcha = captcha.ToString();
            txtCaptcha.Text = currentCaptcha;
        }

        private void RefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            txtCaptchaInput.Clear();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;
            string captchaInput = txtCaptchaInput.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtMessage.Text = "Введите логин и пароль";
                return;
            }

            if (string.IsNullOrEmpty(captchaInput))
            {
                txtMessage.Text = "Введите каптчу";
                return;
            }

            if (captchaInput != currentCaptcha)
            {
                txtMessage.Text = "Неверная каптча";
                GenerateCaptcha();
                txtCaptchaInput.Clear();
                txtCaptchaInput.Focus();
                return;
            }

            // Проверка администратора
            if (login == "admin" && password == "123456")
            {
                AdminWindow adminWindow = new AdminWindow();
                adminWindow.Show();
                this.Close();
                return;
            }

            try
            {
                // Проверка в базе данных
                string patientName = CheckLogin(login, password);

                if (!string.IsNullOrEmpty(patientName))
                {
                    WelcomeWindow welcomeWindow = new WelcomeWindow(patientName);
                    welcomeWindow.Show();
                    this.Close();
                }
                else
                {
                    txtMessage.Text = "Неверный логин или пароль";
                    GenerateCaptcha();
                    txtCaptchaInput.Clear();
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = "Ошибка: " + ex.Message;
                GenerateCaptcha();
            }
        }

        private string CheckLogin(string login, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT p.full_name 
                    FROM patients p
                    WHERE p.login = @login AND p.pwd = @password";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        return result.ToString();
                    }
                    else
                    {
                        return "";
                    }
                }
            }
        }
    }
}