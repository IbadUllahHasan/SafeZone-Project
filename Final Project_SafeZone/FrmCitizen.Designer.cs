namespace Final_Project_SafeZone
{
    partial class FrmCitizen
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
            this.pnlNew = new System.Windows.Forms.Panel();
            this.lblNewTitle = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblPeople = new System.Windows.Forms.Label();
            this.numPeople = new System.Windows.Forms.NumericUpDown();
            this.chkChildren = new System.Windows.Forms.CheckBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.lstMyRequests = new System.Windows.Forms.ListBox();
            this.pnlNew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPeople)).BeginInit();
            this.pnlList.SuspendLayout();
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
            // pnlNew
            //
            this.pnlNew.BackColor = System.Drawing.Color.White;
            this.pnlNew.Controls.Add(this.lblNewTitle);
            this.pnlNew.Controls.Add(this.lblType);
            this.pnlNew.Controls.Add(this.cmbType);
            this.pnlNew.Controls.Add(this.lblLocation);
            this.pnlNew.Controls.Add(this.txtLocation);
            this.pnlNew.Controls.Add(this.lblPeople);
            this.pnlNew.Controls.Add(this.numPeople);
            this.pnlNew.Controls.Add(this.chkChildren);
            this.pnlNew.Controls.Add(this.lblMessage);
            this.pnlNew.Controls.Add(this.btnSubmit);
            this.pnlNew.Location = new System.Drawing.Point(30, 80);
            this.pnlNew.Name = "pnlNew";
            this.pnlNew.Size = new System.Drawing.Size(400, 440);
            //
            // lblNewTitle
            //
            this.lblNewTitle.AutoSize = true;
            this.lblNewTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNewTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblNewTitle.Location = new System.Drawing.Point(24, 22);
            this.lblNewTitle.Name = "lblNewTitle";
            this.lblNewTitle.Text = "New request";
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblType.Location = new System.Drawing.Point(24, 68);
            this.lblType.Name = "lblType";
            this.lblType.Text = "Request type";
            //
            // cmbType
            //
            this.cmbType.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cmbType.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] { "Medical", "Shelter", "Food" });
            this.cmbType.Location = new System.Drawing.Point(24, 90);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(352, 28);
            this.cmbType.TabIndex = 1;
            //
            // lblLocation
            //
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblLocation.Location = new System.Drawing.Point(24, 136);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Text = "Location";
            //
            // txtLocation
            //
            this.txtLocation.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLocation.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.txtLocation.Location = new System.Drawing.Point(24, 158);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(352, 27);
            this.txtLocation.TabIndex = 2;
            //
            // lblPeople
            //
            this.lblPeople.AutoSize = true;
            this.lblPeople.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblPeople.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPeople.Location = new System.Drawing.Point(24, 204);
            this.lblPeople.Name = "lblPeople";
            this.lblPeople.Text = "People affected";
            //
            // numPeople
            //
            this.numPeople.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.numPeople.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPeople.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numPeople.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.numPeople.Location = new System.Drawing.Point(24, 226);
            this.numPeople.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPeople.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numPeople.Name = "numPeople";
            this.numPeople.Size = new System.Drawing.Size(120, 27);
            this.numPeople.TabIndex = 3;
            this.numPeople.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // chkChildren
            //
            this.chkChildren.AutoSize = true;
            this.chkChildren.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkChildren.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.chkChildren.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.chkChildren.Location = new System.Drawing.Point(24, 274);
            this.chkChildren.Name = "chkChildren";
            this.chkChildren.TabIndex = 4;
            this.chkChildren.Text = "Children involved";
            this.chkChildren.UseVisualStyleBackColor = true;
            //
            // lblMessage
            //
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(214, 69, 65);
            this.lblMessage.Location = new System.Drawing.Point(24, 318);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Text = "";
            //
            // btnSubmit
            //
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(214, 69, 65);
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(24, 374);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(352, 42);
            this.btnSubmit.TabIndex = 5;
            this.btnSubmit.Text = "Send request";
            this.btnSubmit.UseVisualStyleBackColor = false;
            //
            // pnlList
            //
            this.pnlList.BackColor = System.Drawing.Color.White;
            this.pnlList.Controls.Add(this.lblListTitle);
            this.pnlList.Controls.Add(this.lstMyRequests);
            this.pnlList.Location = new System.Drawing.Point(460, 80);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(410, 440);
            //
            // lblListTitle
            //
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblListTitle.Location = new System.Drawing.Point(24, 22);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Text = "My requests";
            //
            // lstMyRequests
            //
            this.lstMyRequests.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lstMyRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstMyRequests.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstMyRequests.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lstMyRequests.FormattingEnabled = true;
            this.lstMyRequests.ItemHeight = 17;
            this.lstMyRequests.Location = new System.Drawing.Point(24, 64);
            this.lstMyRequests.Name = "lstMyRequests";
            this.lstMyRequests.Size = new System.Drawing.Size(362, 340);
            this.lstMyRequests.TabIndex = 6;
            //
            // FrmCitizen
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.pnlNew);
            this.Controls.Add(this.pnlList);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmCitizen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SafeZone - Citizen";
            this.pnlNew.ResumeLayout(false);
            this.pnlNew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPeople)).EndInit();
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlNew;
        private System.Windows.Forms.Label lblNewTitle;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblPeople;
        private System.Windows.Forms.NumericUpDown numPeople;
        private System.Windows.Forms.CheckBox chkChildren;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.ListBox lstMyRequests;
    }
}