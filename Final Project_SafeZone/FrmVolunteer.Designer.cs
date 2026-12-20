namespace Final_Project_SafeZone
{
    partial class FrmVolunteer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnLogout = new Button();
            pnlOpen = new Panel();
            lblOpenTitle = new Label();
            lstOpen = new ListBox();
            lblDetails = new Label();
            btnAccept = new Button();
            pnlTasks = new Panel();
            btnComplete = new Button();
            lblTasksTitle = new Label();
            lstMyTasks = new ListBox();
            pnlOpen.SuspendLayout();
            pnlTasks.SuspendLayout();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(31, 41, 55);
            lblWelcome.Location = new Point(28, 22);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(108, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F);
            btnLogout.ForeColor = Color.FromArgb(31, 41, 55);
            btnLogout.Location = new Point(770, 24);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 34);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // pnlOpen
            // 
            pnlOpen.BackColor = Color.White;
            pnlOpen.Controls.Add(lblOpenTitle);
            pnlOpen.Controls.Add(lstOpen);
            pnlOpen.Controls.Add(lblDetails);
            pnlOpen.Controls.Add(btnAccept);
            pnlOpen.Location = new Point(30, 80);
            pnlOpen.Name = "pnlOpen";
            pnlOpen.Size = new Size(440, 440);
            pnlOpen.TabIndex = 1;
            // 
            // lblOpenTitle
            // 
            lblOpenTitle.AutoSize = true;
            lblOpenTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblOpenTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblOpenTitle.Location = new Point(24, 22);
            lblOpenTitle.Name = "lblOpenTitle";
            lblOpenTitle.Size = new Size(119, 21);
            lblOpenTitle.TabIndex = 0;
            lblOpenTitle.Text = "Open requests";
            // 
            // lstOpen
            // 
            lstOpen.BackColor = Color.FromArgb(249, 250, 251);
            lstOpen.BorderStyle = BorderStyle.None;
            lstOpen.Font = new Font("Segoe UI", 10F);
            lstOpen.ForeColor = Color.FromArgb(31, 41, 55);
            lstOpen.FormattingEnabled = true;
            lstOpen.Location = new Point(24, 64);
            lstOpen.Name = "lstOpen";
            lstOpen.Size = new Size(392, 221);
            lstOpen.TabIndex = 1;
            // 
            // lblDetails
            // 
            lblDetails.Font = new Font("Segoe UI", 9.5F);
            lblDetails.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetails.Location = new Point(24, 300);
            lblDetails.Name = "lblDetails";
            lblDetails.Size = new Size(392, 60);
            lblDetails.TabIndex = 2;
            lblDetails.Text = "Select a request to see details.";
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.FromArgb(214, 69, 65);
            btnAccept.Cursor = Cursors.Hand;
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnAccept.ForeColor = Color.White;
            btnAccept.Location = new Point(24, 374);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(392, 42);
            btnAccept.TabIndex = 2;
            btnAccept.Text = "Accept task";
            btnAccept.UseVisualStyleBackColor = false;
            // 
            // pnlTasks
            // 
            pnlTasks.BackColor = Color.White;
            pnlTasks.Controls.Add(btnComplete);
            pnlTasks.Controls.Add(lblTasksTitle);
            pnlTasks.Controls.Add(lstMyTasks);
            pnlTasks.Location = new Point(490, 80);
            pnlTasks.Name = "pnlTasks";
            pnlTasks.Size = new Size(380, 440);
            pnlTasks.TabIndex = 2;
            // 
            // btnComplete
            // 
            btnComplete.BackColor = Color.FromArgb(214, 69, 65);
            btnComplete.Cursor = Cursors.Hand;
            btnComplete.FlatAppearance.BorderSize = 0;
            btnComplete.FlatStyle = FlatStyle.Flat;
            btnComplete.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnComplete.ForeColor = Color.White;
            btnComplete.Location = new Point(24, 374);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(332, 42);
            btnComplete.TabIndex = 3;
            btnComplete.Text = "Task Completed";
            btnComplete.UseVisualStyleBackColor = false;
            // 
            // lblTasksTitle
            // 
            lblTasksTitle.AutoSize = true;
            lblTasksTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTasksTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTasksTitle.Location = new Point(24, 22);
            lblTasksTitle.Name = "lblTasksTitle";
            lblTasksTitle.Size = new Size(76, 21);
            lblTasksTitle.TabIndex = 0;
            lblTasksTitle.Text = "My tasks";
            // 
            // lstMyTasks
            // 
            lstMyTasks.BackColor = Color.FromArgb(249, 250, 251);
            lstMyTasks.BorderStyle = BorderStyle.None;
            lstMyTasks.Font = new Font("Segoe UI", 10F);
            lstMyTasks.ForeColor = Color.FromArgb(31, 41, 55);
            lstMyTasks.FormattingEnabled = true;
            lstMyTasks.Location = new Point(24, 64);
            lstMyTasks.Name = "lstMyTasks";
            lstMyTasks.Size = new Size(332, 289);
            lstMyTasks.TabIndex = 3;
            // 
            // FrmVolunteer
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(900, 550);
            Controls.Add(lblWelcome);
            Controls.Add(btnLogout);
            Controls.Add(pnlOpen);
            Controls.Add(pnlTasks);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmVolunteer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SafeZone - Volunteer";
            pnlOpen.ResumeLayout(false);
            pnlOpen.PerformLayout();
            pnlTasks.ResumeLayout(false);
            pnlTasks.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlOpen;
        private System.Windows.Forms.Label lblOpenTitle;
        private System.Windows.Forms.ListBox lstOpen;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Panel pnlTasks;
        private System.Windows.Forms.Label lblTasksTitle;
        private System.Windows.Forms.ListBox lstMyTasks;

        private System.Windows.Forms.Button btnComplete;
    }
}