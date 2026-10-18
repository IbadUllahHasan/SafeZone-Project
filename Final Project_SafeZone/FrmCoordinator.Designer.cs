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
        this.lblWelcome = new System.Windows.Forms.Label();
        this.btnReport = new System.Windows.Forms.Button();
        this.btnLogout = new System.Windows.Forms.Button();
        this.pnlQueue = new System.Windows.Forms.Panel();
        this.lblQueueTitle = new System.Windows.Forms.Label();
        this.lstQueue = new System.Windows.Forms.ListBox();
        this.pnlActions = new System.Windows.Forms.Panel();
        this.lblActionsTitle = new System.Windows.Forms.Label();
        this.lblVolunteer = new System.Windows.Forms.Label();
        this.cmbVolunteer = new System.Windows.Forms.ComboBox();
        this.btnAssign = new System.Windows.Forms.Button();
        this.btnResolve = new System.Windows.Forms.Button();
        this.lblMessage = new System.Windows.Forms.Label();
        this.pnlQueue.SuspendLayout();
        this.pnlActions.SuspendLayout();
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
        // btnReport
        //
        this.btnReport.BackColor = System.Drawing.Color.White;
        this.btnReport.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnReport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
        this.btnReport.FlatAppearance.BorderSize = 1;
        this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnReport.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.btnReport.Location = new System.Drawing.Point(660, 24);
        this.btnReport.Name = "btnReport";
        this.btnReport.Size = new System.Drawing.Size(100, 34);
        this.btnReport.TabIndex = 0;
        this.btnReport.Text = "Report";
        this.btnReport.UseVisualStyleBackColor = false;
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
        this.btnLogout.TabIndex = 1;
        this.btnLogout.Text = "Log out";
        this.btnLogout.UseVisualStyleBackColor = false;
        //
        // pnlQueue
        //
        this.pnlQueue.BackColor = System.Drawing.Color.White;
        this.pnlQueue.Controls.Add(this.lblQueueTitle);
        this.pnlQueue.Controls.Add(this.lstQueue);
        this.pnlQueue.Location = new System.Drawing.Point(30, 80);
        this.pnlQueue.Name = "pnlQueue";
        this.pnlQueue.Size = new System.Drawing.Size(560, 440);
        //
        // lblQueueTitle
        //
        this.lblQueueTitle.AutoSize = true;
        this.lblQueueTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblQueueTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.lblQueueTitle.Location = new System.Drawing.Point(24, 22);
        this.lblQueueTitle.Name = "lblQueueTitle";
        this.lblQueueTitle.Text = "Priority queue";
        //
        // lstQueue
        //
        this.lstQueue.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
        this.lstQueue.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.lstQueue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lstQueue.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.lstQueue.FormattingEnabled = true;
        this.lstQueue.ItemHeight = 17;
        this.lstQueue.Location = new System.Drawing.Point(24, 64);
        this.lstQueue.Name = "lstQueue";
        this.lstQueue.Size = new System.Drawing.Size(512, 340);
        this.lstQueue.TabIndex = 2;
        //
        // pnlActions
        //
        this.pnlActions.BackColor = System.Drawing.Color.White;
        this.pnlActions.Controls.Add(this.lblActionsTitle);
        this.pnlActions.Controls.Add(this.lblVolunteer);
        this.pnlActions.Controls.Add(this.cmbVolunteer);
        this.pnlActions.Controls.Add(this.btnAssign);
        this.pnlActions.Controls.Add(this.btnResolve);
        this.pnlActions.Controls.Add(this.lblMessage);
        this.pnlActions.Location = new System.Drawing.Point(610, 80);
        this.pnlActions.Name = "pnlActions";
        this.pnlActions.Size = new System.Drawing.Size(260, 440);
        //
        // lblActionsTitle
        //
        this.lblActionsTitle.AutoSize = true;
        this.lblActionsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblActionsTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.lblActionsTitle.Location = new System.Drawing.Point(20, 22);
        this.lblActionsTitle.Name = "lblActionsTitle";
        this.lblActionsTitle.Text = "Actions";
        //
        // lblVolunteer
        //
        this.lblVolunteer.AutoSize = true;
        this.lblVolunteer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblVolunteer.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.lblVolunteer.Location = new System.Drawing.Point(20, 68);
        this.lblVolunteer.Name = "lblVolunteer";
        this.lblVolunteer.Text = "Assign to volunteer";
        //
        // cmbVolunteer
        //
        this.cmbVolunteer.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
        this.cmbVolunteer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbVolunteer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbVolunteer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbVolunteer.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.cmbVolunteer.FormattingEnabled = true;
        this.cmbVolunteer.Location = new System.Drawing.Point(20, 90);
        this.cmbVolunteer.Name = "cmbVolunteer";
        this.cmbVolunteer.Size = new System.Drawing.Size(220, 28);
        this.cmbVolunteer.TabIndex = 3;
        //
        // btnAssign
        //
        this.btnAssign.BackColor = System.Drawing.Color.FromArgb(214, 69, 65);
        this.btnAssign.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAssign.FlatAppearance.BorderSize = 0;
        this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAssign.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAssign.ForeColor = System.Drawing.Color.White;
        this.btnAssign.Location = new System.Drawing.Point(20, 140);
        this.btnAssign.Name = "btnAssign";
        this.btnAssign.Size = new System.Drawing.Size(220, 42);
        this.btnAssign.TabIndex = 4;
        this.btnAssign.Text = "Assign";
        this.btnAssign.UseVisualStyleBackColor = false;
        //
        // btnResolve
        //
        this.btnResolve.BackColor = System.Drawing.Color.White;
        this.btnResolve.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnResolve.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
        this.btnResolve.FlatAppearance.BorderSize = 1;
        this.btnResolve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnResolve.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnResolve.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.btnResolve.Location = new System.Drawing.Point(20, 194);
        this.btnResolve.Name = "btnResolve";
        this.btnResolve.Size = new System.Drawing.Size(220, 42);
        this.btnResolve.TabIndex = 5;
        this.btnResolve.Text = "Mark resolved";
        this.btnResolve.UseVisualStyleBackColor = false;
        //
        // lblMessage
        //
        this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(214, 69, 65);
        this.lblMessage.Location = new System.Drawing.Point(20, 254);
        this.lblMessage.Name = "lblMessage";
        this.lblMessage.Size = new System.Drawing.Size(220, 60);
        this.lblMessage.Text = "";
        //
        // FrmCoordinator
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
        this.ClientSize = new System.Drawing.Size(900, 550);
        this.Controls.Add(this.lblWelcome);
        this.Controls.Add(this.btnReport);
        this.Controls.Add(this.btnLogout);
        this.Controls.Add(this.pnlQueue);
        this.Controls.Add(this.pnlActions);
        this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "FrmCoordinator";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "SafeZone - Coordinator";
        this.pnlQueue.ResumeLayout(false);
        this.pnlQueue.PerformLayout();
        this.pnlActions.ResumeLayout(false);
        this.pnlActions.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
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