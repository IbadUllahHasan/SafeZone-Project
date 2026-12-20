using System;
using System.Windows.Forms;

namespace Final_Project_SafeZone
{
    public partial class FrmReport : Form
    {
        public FrmReport()
        {
            InitializeComponent();
            btnBack.Click += btnBack_Click;

            int open = 0, assigned = 0, resolved = 0;
            for (int i = 0; i < Data.RequestCount; i++)
            {
                if (Data.Requests[i].Status == "Open") open++;
                else if (Data.Requests[i].Status == "Assigned" || Data.Requests[i].Status == "Completed") assigned++;
                else resolved++;
            }

            lblOpen.Text = open.ToString();
            lblAssigned.Text = assigned.ToString();
            lblResolved.Text = resolved.ToString();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}