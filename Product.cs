using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static demoB.User;

namespace demoB
{
    public partial class Product : Form
    {
        public Product()
        {
            InitializeComponent();
        }

        private void btnExitUser_Click(object sender, EventArgs e)
        {
            CurrentSession.CurrentUser = null;

            new Authorization().Show();

            this.Close();
        }

        private void Product_Load(object sender, EventArgs e)
        {
            if(CurrentSession.CurrentUser != null)
            {
                if(CurrentSession.CurrentUser.Role == UserRole.Guest)
                    labelUser.Text = $"Пользователь: Гость";
                else
                    labelUser.Text = $"Пользователь: {CurrentSession.CurrentUser.SurName} {CurrentSession.CurrentUser.FirstName} {CurrentSession.CurrentUser.MiddleName}";
            }
        }
    }
}
