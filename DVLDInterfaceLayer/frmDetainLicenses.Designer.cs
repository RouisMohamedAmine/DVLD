namespace DVLDInterfaceLayer
{
    partial class frmDetainLicenses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDetainLicenses));
            this.panel1 = new System.Windows.Forms.Panel();
            this.ctrlDetainInfo1 = new DVLDInterfaceLayer.ctrlDetainInfo();
            this.lblReplacement = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.ctrlLicenseInfo1 = new DVLDInterfaceLayer.ctrlLicenseInfo();
            this.Findpanel = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbFindLicense = new System.Windows.Forms.TextBox();
            this.cbFindLicense = new System.Windows.Forms.ComboBox();
            this.lblLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.lblLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.btnDetain = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.Findpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ctrlDetainInfo1);
            this.panel1.Location = new System.Drawing.Point(29, 550);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(759, 128);
            this.panel1.TabIndex = 156;
            // 
            // ctrlDetainInfo1
            // 
            this.ctrlDetainInfo1.Location = new System.Drawing.Point(-1, -1);
            this.ctrlDetainInfo1.Name = "ctrlDetainInfo1";
            this.ctrlDetainInfo1.Size = new System.Drawing.Size(643, 126);
            this.ctrlDetainInfo1.TabIndex = 0;
            // 
            // lblReplacement
            // 
            this.lblReplacement.AutoSize = true;
            this.lblReplacement.BackColor = System.Drawing.Color.Transparent;
            this.lblReplacement.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReplacement.ForeColor = System.Drawing.Color.Black;
            this.lblReplacement.Location = new System.Drawing.Point(299, 9);
            this.lblReplacement.Name = "lblReplacement";
            this.lblReplacement.Size = new System.Drawing.Size(220, 34);
            this.lblReplacement.TabIndex = 155;
            this.lblReplacement.Text = "Detain License";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.ctrlLicenseInfo1);
            this.panel3.Location = new System.Drawing.Point(29, 115);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(759, 425);
            this.panel3.TabIndex = 154;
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
            this.Findpanel.Location = new System.Drawing.Point(29, 50);
            this.Findpanel.Name = "Findpanel";
            this.Findpanel.Size = new System.Drawing.Size(581, 56);
            this.Findpanel.TabIndex = 153;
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
            // lblLicenseInfo
            // 
            this.lblLicenseInfo.AutoSize = true;
            this.lblLicenseInfo.Enabled = false;
            this.lblLicenseInfo.Location = new System.Drawing.Point(189, 690);
            this.lblLicenseInfo.Name = "lblLicenseInfo";
            this.lblLicenseInfo.Size = new System.Drawing.Size(100, 13);
            this.lblLicenseInfo.TabIndex = 160;
            this.lblLicenseInfo.TabStop = true;
            this.lblLicenseInfo.Text = "Show Licenses Info";
            this.lblLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLicenseInfo_LinkClicked);
            // 
            // lblLicensesHistory
            // 
            this.lblLicensesHistory.AutoSize = true;
            this.lblLicensesHistory.Enabled = false;
            this.lblLicensesHistory.Location = new System.Drawing.Point(55, 690);
            this.lblLicensesHistory.Name = "lblLicensesHistory";
            this.lblLicensesHistory.Size = new System.Drawing.Size(114, 13);
            this.lblLicensesHistory.TabIndex = 159;
            this.lblLicensesHistory.TabStop = true;
            this.lblLicensesHistory.Text = "Show Licenses History";
            this.lblLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLicensesHistory_LinkClicked);
            // 
            // btnDetain
            // 
            this.btnDetain.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDetain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetain.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnDetain.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnDetain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetain.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetain.ForeColor = System.Drawing.Color.Black;
            this.btnDetain.Image = global::DVLDInterfaceLayer.Properties.Resources.drivers_license2;
            this.btnDetain.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDetain.Location = new System.Drawing.Point(678, 690);
            this.btnDetain.Name = "btnDetain";
            this.btnDetain.Size = new System.Drawing.Size(110, 30);
            this.btnDetain.TabIndex = 158;
            this.btnDetain.Text = "      Detain";
            this.btnDetain.UseVisualStyleBackColor = false;
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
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
            this.btnClose.Location = new System.Drawing.Point(562, 690);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 30);
            this.btnClose.TabIndex = 157;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmDetainLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(819, 729);
            this.Controls.Add(this.lblLicenseInfo);
            this.Controls.Add(this.lblLicensesHistory);
            this.Controls.Add(this.btnDetain);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblReplacement);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.Findpanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDetainLicenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detain Licenses";
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.Findpanel.ResumeLayout(false);
            this.Findpanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblReplacement;
        private System.Windows.Forms.Panel panel3;
        private ctrlLicenseInfo ctrlLicenseInfo1;
        private System.Windows.Forms.Panel Findpanel;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbFindLicense;
        private System.Windows.Forms.ComboBox cbFindLicense;
        private ctrlDetainInfo ctrlDetainInfo1;
        private System.Windows.Forms.LinkLabel lblLicenseInfo;
        private System.Windows.Forms.LinkLabel lblLicensesHistory;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.Button btnClose;
    }
}