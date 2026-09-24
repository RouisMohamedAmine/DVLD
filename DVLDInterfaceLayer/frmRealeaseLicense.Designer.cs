namespace DVLDInterfaceLayer
{
    partial class frmRealeaseLicense
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRealeaseLicense));
            this.lblReplacement = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.ctrlLicenseInfo1 = new DVLDInterfaceLayer.ctrlLicenseInfo();
            this.Findpanel = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbFindLicense = new System.Windows.Forms.TextBox();
            this.cbFindLicense = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ctrlReleaseApplicationInfo1 = new DVLDInterfaceLayer.ctrlReleaseApplicationInfo();
            this.lblLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.lblLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.btnRelease = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel3.SuspendLayout();
            this.Findpanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblReplacement
            // 
            this.lblReplacement.AutoSize = true;
            this.lblReplacement.BackColor = System.Drawing.Color.Transparent;
            this.lblReplacement.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReplacement.ForeColor = System.Drawing.Color.Black;
            this.lblReplacement.Location = new System.Drawing.Point(300, 12);
            this.lblReplacement.Name = "lblReplacement";
            this.lblReplacement.Size = new System.Drawing.Size(240, 34);
            this.lblReplacement.TabIndex = 159;
            this.lblReplacement.Text = "Release License";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.ctrlLicenseInfo1);
            this.panel3.Location = new System.Drawing.Point(30, 118);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(759, 425);
            this.panel3.TabIndex = 158;
            // 
            // ctrlLicenseInfo1
            // 
            this.ctrlLicenseInfo1.Location = new System.Drawing.Point(-1, -1);
            this.ctrlLicenseInfo1.Name = "ctrlLicenseInfo1";
            this.ctrlLicenseInfo1.Size = new System.Drawing.Size(759, 425);
            this.ctrlLicenseInfo1.TabIndex = 0;
            // 
            // Findpanel
            // 
            this.Findpanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Findpanel.Controls.Add(this.btnSearch);
            this.Findpanel.Controls.Add(this.label1);
            this.Findpanel.Controls.Add(this.tbFindLicense);
            this.Findpanel.Controls.Add(this.cbFindLicense);
            this.Findpanel.Location = new System.Drawing.Point(30, 53);
            this.Findpanel.Name = "Findpanel";
            this.Findpanel.Size = new System.Drawing.Size(581, 56);
            this.Findpanel.TabIndex = 157;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.Black;
            this.btnSearch.Image = global::DVLDInterfaceLayer.Properties.Resources.magnifying_glass;
            this.btnSearch.Location = new System.Drawing.Point(500, 9);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(45, 38);
            this.btnSearch.TabIndex = 66;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(21, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Find By :";
            // 
            // tbFindLicense
            // 
            this.tbFindLicense.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbFindLicense.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFindLicense.Location = new System.Drawing.Point(260, 22);
            this.tbFindLicense.Name = "tbFindLicense";
            this.tbFindLicense.Size = new System.Drawing.Size(194, 21);
            this.tbFindLicense.TabIndex = 6;
            // 
            // cbFindLicense
            // 
            this.cbFindLicense.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbFindLicense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbFindLicense.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbFindLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFindLicense.FormattingEnabled = true;
            this.cbFindLicense.Items.AddRange(new object[] {
            "Local License ID",
            "Application ID"});
            this.cbFindLicense.Location = new System.Drawing.Point(99, 21);
            this.cbFindLicense.Name = "cbFindLicense";
            this.cbFindLicense.Size = new System.Drawing.Size(155, 21);
            this.cbFindLicense.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ctrlReleaseApplicationInfo1);
            this.panel1.Location = new System.Drawing.Point(30, 553);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(759, 159);
            this.panel1.TabIndex = 160;
            // 
            // ctrlReleaseApplicationInfo1
            // 
            this.ctrlReleaseApplicationInfo1.Location = new System.Drawing.Point(-1, -5);
            this.ctrlReleaseApplicationInfo1.Name = "ctrlReleaseApplicationInfo1";
            this.ctrlReleaseApplicationInfo1.Size = new System.Drawing.Size(663, 171);
            this.ctrlReleaseApplicationInfo1.TabIndex = 0;
            // 
            // lblLicenseInfo
            // 
            this.lblLicenseInfo.AutoSize = true;
            this.lblLicenseInfo.Enabled = false;
            this.lblLicenseInfo.Location = new System.Drawing.Point(190, 720);
            this.lblLicenseInfo.Name = "lblLicenseInfo";
            this.lblLicenseInfo.Size = new System.Drawing.Size(100, 13);
            this.lblLicenseInfo.TabIndex = 164;
            this.lblLicenseInfo.TabStop = true;
            this.lblLicenseInfo.Text = "Show Licenses Info";
            this.lblLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLicenseInfo_LinkClicked);
            // 
            // lblLicensesHistory
            // 
            this.lblLicensesHistory.AutoSize = true;
            this.lblLicensesHistory.Enabled = false;
            this.lblLicensesHistory.Location = new System.Drawing.Point(56, 720);
            this.lblLicensesHistory.Name = "lblLicensesHistory";
            this.lblLicensesHistory.Size = new System.Drawing.Size(114, 13);
            this.lblLicensesHistory.TabIndex = 163;
            this.lblLicensesHistory.TabStop = true;
            this.lblLicensesHistory.Text = "Show Licenses History";
            this.lblLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLicensesHistory_LinkClicked);
            // 
            // btnRelease
            // 
            this.btnRelease.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRelease.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRelease.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRelease.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnRelease.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRelease.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRelease.ForeColor = System.Drawing.Color.Black;
            this.btnRelease.Image = global::DVLDInterfaceLayer.Properties.Resources.drivers_license2;
            this.btnRelease.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRelease.Location = new System.Drawing.Point(679, 720);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(110, 30);
            this.btnRelease.TabIndex = 162;
            this.btnRelease.Text = "      Release";
            this.btnRelease.UseVisualStyleBackColor = false;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Image = global::DVLDInterfaceLayer.Properties.Resources.close2;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(563, 720);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 30);
            this.btnClose.TabIndex = 161;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmRealeaseLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 761);
            this.Controls.Add(this.lblLicenseInfo);
            this.Controls.Add(this.lblLicensesHistory);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblReplacement);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.Findpanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRealeaseLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Realease License";
            this.panel3.ResumeLayout(false);
            this.Findpanel.ResumeLayout(false);
            this.Findpanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblReplacement;
        private System.Windows.Forms.Panel panel3;
        private ctrlLicenseInfo ctrlLicenseInfo1;
        private System.Windows.Forms.Panel Findpanel;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbFindLicense;
        private System.Windows.Forms.ComboBox cbFindLicense;
        private System.Windows.Forms.Panel panel1;
        private ctrlReleaseApplicationInfo ctrlReleaseApplicationInfo1;
        private System.Windows.Forms.LinkLabel lblLicenseInfo;
        private System.Windows.Forms.LinkLabel lblLicensesHistory;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.Button btnClose;
    }
}