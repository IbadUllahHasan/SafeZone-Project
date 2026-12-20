using System;
using System.Windows.Forms;

namespace Final_Project_SafeZone
{
    public partial class FrmVolunteer : Form
    {
        private Volunteer me;

        public FrmVolunteer()
        {
            InitializeComponent();
            me = (Volunteer)Data.CurrentUser;
            lblWelcome.Text = "Welcome, " + me.FullName;

            btnAccept.Click += btnAccept_Click;
            btnLogout.Click += btnLogout_Click;
            btnComplete.Click += btnComplete_Click;
            lstOpen.SelectedIndexChanged += lstOpen_SelectedIndexChanged;

            RefreshLists();
        }

        private void RefreshLists()
        {
            Data.SortRequests();
            lstOpen.Items.Clear();
            lstMyTasks.Items.Clear();

            for (int i = 0; i < Data.RequestCount; i++)
            {
                HelpRequest r = Data.Requests[i];
                if (r.Status == "Open")
                    lstOpen.Items.Add(r);
                if (r.AssignedTo == me)
                    lstMyTasks.Items.Add(r);
            }
        }

        private void lstOpen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstOpen.SelectedItem == null)
            {
                lblDetails.Text = "Select a request to see details.";
                return;
            }
            HelpRequest r = (HelpRequest)lstOpen.SelectedItem;
            lblDetails.Text = r.Details();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (lstOpen.SelectedItem == null)
            {
                lblDetails.Text = "Select a request first.";
                return;
            }

            HelpRequest r = (HelpRequest)lstOpen.SelectedItem;
            r.Status = "Assigned";
            r.AssignedTo = me;
            RefreshLists();
        }
        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (lstMyTasks.SelectedItem == null)
            {
                lblDetails.Text = "Select one of your tasks first.";
                return;
            }

            HelpRequest r = (HelpRequest)lstMyTasks.SelectedItem;
            if (r.Status != "Assigned")
            {
                lblDetails.Text = "This task is not waiting for completion.";
                return;
            }

            r.Status = "Completed";
            RefreshLists();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}