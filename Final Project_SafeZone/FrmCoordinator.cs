using System;
using System.Windows.Forms;

namespace Final_Project_SafeZone
{
    public partial class FrmCoordinator : Form
    {
        public FrmCoordinator()
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + Data.CurrentUser.FullName;

            // Fill the volunteer dropdown
            for (int i = 0; i < Data.UserCount; i++)
            {
                if (Data.Users[i] is Volunteer)
                    cmbVolunteer.Items.Add(Data.Users[i]);
            }

            btnAssign.Click += btnAssign_Click;
            btnResolve.Click += btnResolve_Click;
            btnReport.Click += btnReport_Click;
            btnLogout.Click += btnLogout_Click;

            RefreshQueue();
        }

        private void RefreshQueue()
        {
            Data.SortRequests();
            lstQueue.Items.Clear();
            for (int i = 0; i < Data.RequestCount; i++)
            {
                if (Data.Requests[i].Status != "Resolved")
                    lstQueue.Items.Add(Data.Requests[i]);
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (lstQueue.SelectedItem == null || cmbVolunteer.SelectedItem == null)
            {
                lblMessage.Text = "Select a request and a volunteer.";
                return;
            }

            HelpRequest r = (HelpRequest)lstQueue.SelectedItem;
            if (r.Status != "Open")
            {
                lblMessage.Text = "Only open requests can be assigned.";
                return;
            }

            r.AssignedTo = (Volunteer)cmbVolunteer.SelectedItem;
            r.Status = "Assigned";
            RefreshQueue();
        }

        private void btnResolve_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (lstQueue.SelectedItem == null)
            {
                lblMessage.Text = "Select a request first.";
                return;
            }

            HelpRequest r = (HelpRequest)lstQueue.SelectedItem;
            if (r.Status != "Completed")
            {
                lblMessage.Text = "The volunteer has not marked this task completed yet.";
                return;
            }

            r.Status = "Resolved";
            RefreshQueue();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            FrmReport report = new FrmReport();
            report.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}