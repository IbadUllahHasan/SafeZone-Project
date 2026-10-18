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
        this.lblTitle = new System.Windows.Forms.Label();
        this.btnBack = new System.Windows.Forms.Button();
        this.pnlOpen = new System.Windows.Forms.Panel();
        this.lblOpenCaption = new System.Windows.Forms.Label();
        this.lblOpen = new System.Windows.Forms.Label();
        this.pnlAssigned = new System.Windows.Forms.Panel();
        this.lblAssignedCaption = new System.Windows.Forms.Label();
        this.lblAssigned = new System.Windows.Forms.Label();
        this.pnlResolved = new System.Windows.Forms.Panel();
        this.lblResolvedCaption = new System.Windows.Forms.Label();
        this.lblResolved = new System.Windows.Forms.Label();
        this.pnlOpen.SuspendLayout();
        this.pnlAssigned.SuspendLayout();
        this.pnlResolved.SuspendLayout();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.lblTitle.Location = new System.Drawing.Point(28, 22);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Text = "Report";
        //
        // btnBack
        //
        this.btnBack.BackColor = System.Drawing.Color.White;
        this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
        this.btnBack.FlatAppearance.BorderSize = 1;
        this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnBack.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
        this.btnBack.Location = new System.Drawing.Point(770, 24);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(100, 34);
        this.btnBack.TabIndex = 0;
        this.btnBack.Text = "Back";
        this.btnBack.UseVisualStyleBackColor = false;
        //
        // pnlOpen
        //
        this.pnlOpen.BackColor = System.Drawing.Color.White;
        this.pnlOpen.Controls.Add(this.lblOpenCaption);
        this.pnlOpen.Controls.Add(this.lblOpen);
        this.pnlOpen.Location = new System.Drawing.Point(30, 100);
        this.pnlOpen.Name = "pnlOpen";
        this.pnlOpen.Size = new System.Drawing.Size(270, 180);
        //
        // lblOpenCaption
        //
        this.lblOpenCaption.AutoSize = true;
        this.lblOpenCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblOpenCaption.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.lblOpenCaption.Location = new System.Drawing.Point(24, 24);
        this.lblOpenCaption.Name = "lblOpenCaption";
        this.lblOpenCaption.Text = "Open";
        //
        // lblOpen
        //
        this.lblOpen.AutoSize = true;
        this.lblOpen.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblOpen.ForeColor = System.Drawing.Color.FromArgb(214, 69, 65);
        this.lblOpen.Location = new System.Drawing.Point(20, 70);
        this.lblOpen.Name = "lblOpen";
        this.lblOpen.Text = "0";
        //
        // pnlAssigned
        //
        this.pnlAssigned.BackColor = System.Drawing.Color.White;
        this.pnlAssigned.Controls.Add(this.lblAssignedCaption);
        this.pnlAssigned.Controls.Add(this.lblAssigned);
        this.pnlAssigned.Location = new System.Drawing.Point(315, 100);
        this.pnlAssigned.Name = "pnlAssigned";
        this.pnlAssigned.Size = new System.Drawing.Size(270, 180);
        //
        // lblAssignedCaption
        //
        this.lblAssignedCaption.AutoSize = true;
        this.lblAssignedCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblAssignedCaption.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.lblAssignedCaption.Location = new System.Drawing.Point(24, 24);
        this.lblAssignedCaption.Name = "lblAssignedCaption";
        this.lblAssignedCaption.Text = "Assigned";
        //
        // lblAssigned
        //
        this.lblAssigned.AutoSize = true;
        this.lblAssigned.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblAssigned.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
        this.lblAssigned.Location = new System.Drawing.Point(20, 70);
        this.lblAssigned.Name = "lblAssigned";
        this.lblAssigned.Text = "0";
        //
        // pnlResolved
        //
        this.pnlResolved.BackColor = System.Drawing.Color.White;
        this.pnlResolved.Controls.Add(this.lblResolvedCaption);
        this.pnlResolved.Controls.Add(this.lblResolved);
        this.pnlResolved.Location = new System.Drawing.Point(600, 100);
        this.pnlResolved.Name = "pnlResolved";
        this.pnlResolved.Size = new System.Drawing.Size(270, 180);
        //
        // lblResolvedCaption
        //
        this.lblResolvedCaption.AutoSize = true;
        this.lblResolvedCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblResolvedCaption.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.lblResolvedCaption.Location = new System.Drawing.Point(24, 24);
        this.lblResolvedCaption.Name = "lblResolvedCaption";
        this.lblResolvedCaption.Text = "Resolved";
        //
        // lblResolved
        //
        this.lblResolved.AutoSize = true;
        this.lblResolved.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblResolved.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
        this.lblResolved.Location = new System.Drawing.Point(20, 70);
        this.lblResolved.Name = "lblResolved";
        this.lblResolved.Text = "0";
        //
        // FrmReport
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
        this.ClientSize = new System.Drawing.Size(900, 550);
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this.btnBack);
        this.Controls.Add(this.pnlOpen);
        this.Controls.Add(this.pnlAssigned);
        this.Controls.Add(this.pnlResolved);
        this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "FrmReport";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "SafeZone - Report";
        this.pnlOpen.ResumeLayout(false);
        this.pnlOpen.PerformLayout();
        this.pnlAssigned.ResumeLayout(false);
        this.pnlAssigned.PerformLayout();
        this.pnlResolved.ResumeLayout(false);
        this.pnlResolved.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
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