namespace Final_Project_SafeZone
{
    partial class FrmReport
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
            lblTitle = new Label();
            btnBack = new Button();
            pnlOpen = new Panel();
            lblOpenCaption = new Label();
            lblOpen = new Label();
            pnlAssigned = new Panel();
            lblAssignedCaption = new Label();
            lblAssigned = new Label();
            pnlResolved = new Panel();
            lblResolvedCaption = new Label();
            lblResolved = new Label();
            pnlOpen.SuspendLayout();
            pnlAssigned.SuspendLayout();
            pnlResolved.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(28, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(84, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Report";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(229, 231, 235);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9.5F);
            btnBack.ForeColor = Color.FromArgb(31, 41, 55);
            btnBack.Location = new Point(770, 24);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 34);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // pnlOpen
            // 
            pnlOpen.BackColor = Color.White;
            pnlOpen.Controls.Add(lblOpenCaption);
            pnlOpen.Controls.Add(lblOpen);
            pnlOpen.Location = new Point(30, 100);
            pnlOpen.Name = "pnlOpen";
            pnlOpen.Size = new Size(270, 180);
            pnlOpen.TabIndex = 1;
            // 
            // lblOpenCaption
            // 
            lblOpenCaption.AutoSize = true;
            lblOpenCaption.Font = new Font("Segoe UI", 10F);
            lblOpenCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblOpenCaption.Location = new Point(24, 24);
            lblOpenCaption.Name = "lblOpenCaption";
            lblOpenCaption.Size = new Size(43, 19);
            lblOpenCaption.TabIndex = 0;
            lblOpenCaption.Text = "Open";
            // 
            // lblOpen
            // 
            lblOpen.AutoSize = true;
            lblOpen.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblOpen.ForeColor = Color.FromArgb(214, 69, 65);
            lblOpen.Location = new Point(20, 70);
            lblOpen.Name = "lblOpen";
            lblOpen.Size = new Size(56, 65);
            lblOpen.TabIndex = 1;
            lblOpen.Text = "0";
            // 
            // pnlAssigned
            // 
            pnlAssigned.BackColor = Color.White;
            pnlAssigned.Controls.Add(lblAssignedCaption);
            pnlAssigned.Controls.Add(lblAssigned);
            pnlAssigned.Location = new Point(315, 100);
            pnlAssigned.Name = "pnlAssigned";
            pnlAssigned.Size = new Size(270, 180);
            pnlAssigned.TabIndex = 2;
            // 
            // lblAssignedCaption
            // 
            lblAssignedCaption.AutoSize = true;
            lblAssignedCaption.Font = new Font("Segoe UI", 10F);
            lblAssignedCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblAssignedCaption.Location = new Point(24, 24);
            lblAssignedCaption.Name = "lblAssignedCaption";
            lblAssignedCaption.Size = new Size(64, 19);
            lblAssignedCaption.TabIndex = 0;
            lblAssignedCaption.Text = "Assigned";
            // 
            // lblAssigned
            // 
            lblAssigned.AutoSize = true;
            lblAssigned.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblAssigned.ForeColor = Color.FromArgb(217, 119, 6);
            lblAssigned.Location = new Point(20, 70);
            lblAssigned.Name = "lblAssigned";
            lblAssigned.Size = new Size(56, 65);
            lblAssigned.TabIndex = 1;
            lblAssigned.Text = "0";
            // 
            // pnlResolved
            // 
            pnlResolved.BackColor = Color.White;
            pnlResolved.Controls.Add(lblResolvedCaption);
            pnlResolved.Controls.Add(lblResolved);
            pnlResolved.Location = new Point(600, 100);
            pnlResolved.Name = "pnlResolved";
            pnlResolved.Size = new Size(270, 180);
            pnlResolved.TabIndex = 3;
            // 
            // lblResolvedCaption
            // 
            lblResolvedCaption.AutoSize = true;
            lblResolvedCaption.Font = new Font("Segoe UI", 10F);
            lblResolvedCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblResolvedCaption.Location = new Point(24, 24);
            lblResolvedCaption.Name = "lblResolvedCaption";
            lblResolvedCaption.Size = new Size(143, 19);
            lblResolvedCaption.TabIndex = 0;
            lblResolvedCaption.Text = "Resolved / Completed";
            // 
            // lblResolved
            // 
            lblResolved.AutoSize = true;
            lblResolved.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblResolved.ForeColor = Color.FromArgb(22, 163, 74);
            lblResolved.Location = new Point(20, 70);
            lblResolved.Name = "lblResolved";
            lblResolved.Size = new Size(56, 65);
            lblResolved.TabIndex = 1;
            lblResolved.Text = "0";
            // 
            // FrmReport
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(900, 550);
            Controls.Add(lblTitle);
            Controls.Add(btnBack);
            Controls.Add(pnlOpen);
            Controls.Add(pnlAssigned);
            Controls.Add(pnlResolved);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmReport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SafeZone - Report";
            pnlOpen.ResumeLayout(false);
            pnlOpen.PerformLayout();
            pnlAssigned.ResumeLayout(false);
            pnlAssigned.PerformLayout();
            pnlResolved.ResumeLayout(false);
            pnlResolved.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Button btnBack;
    private System.Windows.Forms.Panel pnlOpen;
    private System.Windows.Forms.Label lblOpenCaption;
    private System.Windows.Forms.Label lblOpen;
    private System.Windows.Forms.Panel pnlAssigned;
    private System.Windows.Forms.Label lblAssignedCaption;
    private System.Windows.Forms.Label lblAssigned;
    private System.Windows.Forms.Panel pnlResolved;
    private System.Windows.Forms.Label lblResolvedCaption;
    private System.Windows.Forms.Label lblResolved;
}
}