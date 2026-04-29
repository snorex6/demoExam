using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoB
{
    public partial class Authorization : Form
    {
        static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DemoExam;Integrated Security=true";
        SqlConnection connection = new SqlConnection(connectionString);

        static User user;

        public Authorization()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = textLogin.Text.Trim();
            string password = textPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                    SELECT TOP 1
                        [Роль сотрудника] AS RoleName,
                        [Фамилия] AS SurName,
                        [Имя] AS FirstName,
                        [Отчество] AS MiddleName
                    FROM [Пользователи]
                    WHERE [Логин] = @login AND [Пароль] = @password";

                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                string roleName = Convert.ToString(r["RoleName"]);

                                CurrentSession.CurrentUser = new User
                                {
                                    Role = ParseRole(roleName),
                                    SurName = Convert.ToString(r["SurName"]),
                                    FirstName = Convert.ToString(r["FirstName"]),
                                    MiddleName = Convert.ToString(r["MiddleName"])
                                };

                                new Product().Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения/запроса:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private User.UserRole ParseRole(string roleName)
        {
            switch (roleName)
            {
                case "Авторизированный клиент":
                    return User.UserRole.Client;

                case "Менеджер":
                    return User.UserRole.Manager;

                case "Администратор":
                    return User.UserRole.Admin;

                default:
                    return User.UserRole.Guest;
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            CurrentSession.CurrentUser = new User
            {
                Role = User.UserRole.Guest
            };

            new Product().Show();
            this.Hide();
        }
    }
}
