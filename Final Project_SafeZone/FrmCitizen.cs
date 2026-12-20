using System;
using System.Windows.Forms;

namespace Final_Project_SafeZone
{
    public partial class FrmCitizen : Form
    {
        private Citizen me;

        public FrmCitizen()
        {
            InitializeComponent();
            me = (Citizen)Data.CurrentUser;
            lblWelcome.Text = "Welcome, " + me.FullName;
            cmbType.SelectedIndex = 0;

            btnSubmit.Click += btnSubmit_Click;
            btnLogout.Click += btnLogout_Click;

            RefreshList();
        }

        private void RefreshList()
        {
            lstMyRequests.Items.Clear();
            for (int i = 0; i < Data.RequestCount; i++)
            {
                if (Data.Requests[i].Owner == me)
                    lstMyRequests.Items.Add(Data.Requests[i]);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            try
            {
                string location = txtLocation.Text.Trim();
                if (location == "")
                    throw new Exception("Location cannot be empty.");

                int people = (int)numPeople.Value;
                bool children = chkChildren.Checked;

                HelpRequest r;
                if (cmbType.Text == "Medical") r = new MedicalRequest(me, location, people, children);
                else if (cmbType.Text == "Shelter") r = new ShelterRequest(me, location, people, children);
                else r = new FoodRequest(me, location, people, children);

                Data.AddRequest(r);

                txtLocation.Clear();
                numPeople.Value = 1;
                chkChildren.Checked = false;
                RefreshList();
            }
            catch (ArgumentOutOfRangeException)
            {
                lblMessage.Text = "People count must be at least 1.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();   // returns to the login form
        }
    }
}