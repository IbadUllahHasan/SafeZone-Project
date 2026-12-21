namespace Final_Project_SafeZone
{
    partial class FrmCoordinator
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
            btnReport = new Button();
            btnLogout = new Button();
            pnlQueue = new Panel();
            lblQueueTitle = new Label();
            lstQueue = new ListBox();
            pnlActions = new Panel();
            lblActionsTitle = new Label();
            lblVolunteer = new Label();
            cmbVolunteer = new ComboBox();
            btnAssign = new Button();
            btnResolve = new Button();
            lblMessage = new Label();
            pnlQueue.SuspendLayout();
            pnlActions.SuspendLayout();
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
            // btnReport
            // 
            btnReport.BackColor = Color.White;
            btnReport.Cursor = Cursors.Hand;
            btnReport.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Segoe UI", 9.5F);
            btnReport.ForeColor = Color.FromArgb(31, 41, 55);
            btnReport.Location = new Point(660, 24);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(100, 34);
            btnReport.TabIndex = 0;
            btnReport.Text = "Report";
            btnReport.UseVisualStyleBackColor = false;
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
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // pnlQueue
            // 
            pnlQueue.BackColor = Color.White;
            pnlQueue.Controls.Add(lblQueueTitle);
            pnlQueue.Controls.Add(lstQueue);
            pnlQueue.Location = new Point(30, 80);
            pnlQueue.Name = "pnlQueue";
            pnlQueue.Size = new Size(560, 440);
            pnlQueue.TabIndex = 2;
            // 
            // lblQueueTitle
            // 
            lblQueueTitle.AutoSize = true;
            lblQueueTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQueueTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblQueueTitle.Location = new Point(24, 22);
            lblQueueTitle.Name = "lblQueueTitle";
            lblQueueTitle.Size = new Size(119, 21);
            lblQueueTitle.TabIndex = 0;
            lblQueueTitle.Text = "Priority queue";
            // 
            // lstQueue
            // 
            lstQueue.BackColor = Color.FromArgb(249, 250, 251);
            lstQueue.BorderStyle = BorderStyle.None;
            lstQueue.Font = new Font("Segoe UI", 10F);
            lstQueue.ForeColor = Color.FromArgb(31, 41, 55);
            lstQueue.FormattingEnabled = true;
            lstQueue.Location = new Point(24, 64);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(512, 340);
            lstQueue.TabIndex = 2;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.White;
            pnlActions.Controls.Add(lblActionsTitle);
            pnlActions.Controls.Add(lblVolunteer);
            pnlActions.Controls.Add(cmbVolunteer);
            pnlActions.Controls.Add(btnAssign);
            pnlActions.Controls.Add(btnResolve);
            pnlActions.Controls.Add(lblMessage);
            pnlActions.Location = new Point(610, 80);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(260, 440);
            pnlActions.TabIndex = 3;
            // 
            // lblActionsTitle
            // 
            lblActionsTitle.AutoSize = true;
            lblActionsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblActionsTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblActionsTitle.Location = new Point(20, 22);
            lblActionsTitle.Name = "lblActionsTitle";
            lblActionsTitle.Size = new Size(67, 21);
            lblActionsTitle.TabIndex = 0;
            lblActionsTitle.Text = "Actions";
            // 
            // lblVolunteer
            // 
            lblVolunteer.AutoSize = true;
            lblVolunteer.Font = new Font("Segoe UI", 9F);
            lblVolunteer.ForeColor = Color.FromArgb(107, 114, 128);
            lblVolunteer.Location = new Point(20, 68);
            lblVolunteer.Name = "lblVolunteer";
            lblVolunteer.Size = new Size(109, 15);
            lblVolunteer.TabIndex = 1;
            lblVolunteer.Text = "Assign to volunteer";
            // 
            // cmbVolunteer
            // 
            cmbVolunteer.BackColor = Color.FromArgb(249, 250, 251);
            cmbVolunteer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVolunteer.FlatStyle = FlatStyle.Flat;
            cmbVolunteer.Font = new Font("Segoe UI", 10.5F);
            cmbVolunteer.ForeColor = Color.FromArgb(31, 41, 55);
            cmbVolunteer.FormattingEnabled = true;
            cmbVolunteer.Location = new Point(20, 90);
            cmbVolunteer.Name = "cmbVolunteer";
            cmbVolunteer.Size = new Size(220, 27);
            cmbVolunteer.TabIndex = 3;
            // 
            // btnAssign
            // 
            btnAssign.BackColor = Color.FromArgb(214, 69, 65);
            btnAssign.Cursor = Cursors.Hand;
            btnAssign.FlatAppearance.BorderSize = 0;
            btnAssign.FlatStyle = FlatStyle.Flat;
            btnAssign.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnAssign.ForeColor = Color.White;
            btnAssign.Location = new Point(20, 140);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(220, 42);
            btnAssign.TabIndex = 4;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = false;
            // 
            // btnResolve
            // 
            btnResolve.BackColor = Color.White;
            btnResolve.Cursor = Cursors.Hand;
            btnResolve.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnResolve.FlatStyle = FlatStyle.Flat;
            btnResolve.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnResolve.ForeColor = Color.FromArgb(31, 41, 55);
            btnResolve.Location = new Point(20, 194);
            btnResolve.Name = "btnResolve";
            btnResolve.Size = new Size(220, 42);
            btnResolve.TabIndex = 5;
            btnResolve.Text = "Confirm Completion";
            btnResolve.UseVisualStyleBackColor = false;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 9F);
            lblMessage.ForeColor = Color.FromArgb(214, 69, 65);
            lblMessage.Location = new Point(20, 254);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(220, 60);
            lblMessage.TabIndex = 6;
            // 
            // FrmCoordinator
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(900, 550);
            Controls.Add(lblWelcome);
            Controls.Add(btnReport);
            Controls.Add(btnLogout);
            Controls.Add(pnlQueue);
            Controls.Add(pnlActions);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmCoordinator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SafeZone - Coordinator";
            pnlQueue.ResumeLayout(false);
            pnlQueue.PerformLayout();
            pnlActions.ResumeLayout(false);
            pnlActions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
    private System.Windows.Forms.Button btnReport;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Panel pnlQueue;
    private System.Windows.Forms.Label lblQueueTitle;
    private System.Windows.Forms.ListBox lstQueue;
    private System.Windows.Forms.Panel pnlActions;
    private System.Windows.Forms.Label lblActionsTitle;
    private System.Windows.Forms.Label lblVolunteer;
    private System.Windows.Forms.ComboBox cmbVolunteer;
    private System.Windows.Forms.Button btnAssign;
    private System.Windows.Forms.Button btnResolve;
    private System.Windows.Forms.Label lblMessage;
}
}