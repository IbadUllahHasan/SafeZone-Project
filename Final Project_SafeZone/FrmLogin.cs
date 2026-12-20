using System;
using System.Windows.Forms;

namespace Final_Project_SafeZone
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            Data.Init();                       // create users + sample data once
            cmbRole.SelectedIndex = 0;
            btnLogin.Click += btnLogin_Click;  // connect the button to the method below
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            User user = Data.FindUser(txtUsername.Text.Trim(), txtPassword.Text);

            if (user == null || user.RoleName() != cmbRole.Text)
            {
                lblError.Text = "Wrong username, password or role.";
                return;
            }

            Data.CurrentUser = user;
            txtPassword.Clear();

            // Open the form that matches the logged-in user's type
            Form next;
            if (user is Citizen) next = new FrmCitizen();
            else if (user is Volunteer) next = new FrmVolunteer();
            else next = new FrmCoordinator();

            this.Hide();
            next.ShowDialog();   // code pauses here until that form is closed
            this.Show();
        }
    }
}