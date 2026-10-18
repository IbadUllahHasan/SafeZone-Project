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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlOpen = new System.Windows.Forms.Panel();
            this.lblOpenTitle = new System.Windows.Forms.Label();
            this.lstOpen = new System.Windows.Forms.ListBox();
            this.lblDetails = new System.Windows.Forms.Label();
            this.btnAccept = new System.Windows.Forms.Button();
            this.pnlTasks = new System.Windows.Forms.Panel();
            this.lblTasksTitle = new System.Windows.Forms.Label();
            this.lstMyTasks = new System.Windows.Forms.ListBox();
            this.pnlOpen.SuspendLayout();
            this.pnlTasks.SuspendLayout();
            this.SuspendLayout();
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblWelcome.Location = new System.Drawing.Point(28, 22);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Text = "Welcome";
            //
            // btnLogout
            //
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnLogout.FlatAppearance.BorderSize = 1;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnLogout.Location = new System.Drawing.Point(770, 24);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 34);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            //
            // pnlOpen
            //
            this.pnlOpen.BackColor = System.Drawing.Color.White;
            this.pnlOpen.Controls.Add(this.lblOpenTitle);
            this.pnlOpen.Controls.Add(this.lstOpen);
            this.pnlOpen.Controls.Add(this.lblDetails);
            this.pnlOpen.Controls.Add(this.btnAccept);
            this.pnlOpen.Location = new System.Drawing.Point(30, 80);
            this.pnlOpen.Name = "pnlOpen";
            this.pnlOpen.Size = new System.Drawing.Size(440, 440);
            //
            // lblOpenTitle
            //
            this.lblOpenTitle.AutoSize = true;
            this.lblOpenTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOpenTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblOpenTitle.Location = new System.Drawing.Point(24, 22);
            this.lblOpenTitle.Name = "lblOpenTitle";
            this.lblOpenTitle.Text = "Open requests";
            //
            // lstOpen
            //
            this.lstOpen.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lstOpen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstOpen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstOpen.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lstOpen.FormattingEnabled = true;
            this.lstOpen.ItemHeight = 17;
            this.lstOpen.Location = new System.Drawing.Point(24, 64);
            this.lstOpen.Name = "lstOpen";
            this.lstOpen.Size = new System.Drawing.Size(392, 221);
            this.lstOpen.TabIndex = 1;
            //
            // lblDetails
            //
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDetails.Location = new System.Drawing.Point(24, 300);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(392, 60);
            this.lblDetails.Text = "Select a request to see details.";
            //
            // btnAccept
            //
            this.btnAccept.BackColor = System.Drawing.Color.FromArgb(214, 69, 65);
            this.btnAccept.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccept.FlatAppearance.BorderSize = 0;
            this.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccept.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAccept.ForeColor = System.Drawing.Color.White;
            this.btnAccept.Location = new System.Drawing.Point(24, 374);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(392, 42);
            this.btnAccept.TabIndex = 2;
            this.btnAccept.Text = "Accept task";
            this.btnAccept.UseVisualStyleBackColor = false;
            //
            // pnlTasks
            //
            this.pnlTasks.BackColor = System.Drawing.Color.White;
            this.pnlTasks.Controls.Add(this.lblTasksTitle);
            this.pnlTasks.Controls.Add(this.lstMyTasks);
            this.pnlTasks.Location = new System.Drawing.Point(490, 80);
            this.pnlTasks.Name = "pnlTasks";
            this.pnlTasks.Size = new System.Drawing.Size(380, 440);
            //
            // lblTasksTitle
            //
            this.lblTasksTitle.AutoSize = true;
            this.lblTasksTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTasksTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTasksTitle.Location = new System.Drawing.Point(24, 22);
            this.lblTasksTitle.Name = "lblTasksTitle";
            this.lblTasksTitle.Text = "My tasks";
            //
            // lstMyTasks
            //
            this.lstMyTasks.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lstMyTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstMyTasks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstMyTasks.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lstMyTasks.FormattingEnabled = true;
            this.lstMyTasks.ItemHeight = 17;
            this.lstMyTasks.Location = new System.Drawing.Point(24, 64);
            this.lstMyTasks.Name = "lstMyTasks";
            this.lstMyTasks.Size = new System.Drawing.Size(332, 340);
            this.lstMyTasks.TabIndex = 3;
            //
            // FrmVolunteer
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.pnlOpen);
            this.Controls.Add(this.pnlTasks);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmVolunteer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SafeZone - Volunteer";
            this.pnlOpen.ResumeLayout(false);
            this.pnlOpen.PerformLayout();
            this.pnlTasks.ResumeLayout(false);
            this.pnlTasks.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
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
    }
}