namespace DVLDInterfaceLayer
{
    partial class frmRenewLocalLicense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRenewLocalLicense));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabLocalLicenseinfo = new System.Windows.Forms.TabPage();
            this.btnNext = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.ctrlLicenseInfo1 = new DVLDInterfaceLayer.ctrlLicenseInfo();
            this.Findpanel = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbFindLicense = new System.Windows.Forms.TextBox();
            this.cbFindLicense = new System.Windows.Forms.ComboBox();
            this.tabApplicationInfo = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ctrlAppNewLicenseInfo1 = new DVLDInterfaceLayer.ctrlAppNewLicenseInfo();
            this.label2 = new System.Windows.Forms.Label();
            this.lblLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.lblLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.btnRenew = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabLocalLicenseinfo.SuspendLayout();
            this.panel3.SuspendLayout();
            this.Findpanel.SuspendLayout();
            this.tabApplicationInfo.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabLocalLicenseinfo);
            this.tabControl1.Controls.Add(this.tabApplicationInfo);
            this.tabControl1.Location = new System.Drawing.Point(18, 112);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1600, 1165);
            this.tabControl1.TabIndex = 143;
            // 
            // tabLocalLicenseinfo
            // 
            this.tabLocalLicenseinfo.Controls.Add(this.btnNext);
            this.tabLocalLicenseinfo.Controls.Add(this.panel3);
            this.tabLocalLicenseinfo.Controls.Add(this.Findpanel);
            this.tabLocalLicenseinfo.Location = new System.Drawing.Point(8, 39);
            this.tabLocalLicenseinfo.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabLocalLicenseinfo.Name = "tabLocalLicenseinfo";
            this.tabLocalLicenseinfo.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabLocalLicenseinfo.Size = new System.Drawing.Size(1584, 1118);
            this.tabLocalLicenseinfo.TabIndex = 0;
            this.tabLocalLicenseinfo.Text = "Local License Info";
            this.tabLocalLicenseinfo.UseVisualStyleBackColor = true;
            this.tabLocalLicenseinfo.Click += new System.EventHandler(this.tabLocalLicenseinfo_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnNext.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.Black;
            this.btnNext.Image = global::DVLDInterfaceLayer.Properties.Resources.next;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.Location = new System.Drawing.Point(1332, 1027);
            this.btnNext.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(220, 58);
            this.btnNext.TabIndex = 142;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.ctrlLicenseInfo1);
            this.panel3.Location = new System.Drawing.Point(34, 185);
            this.panel3.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1516, 815);
            this.panel3.TabIndex = 23;
            // 
            // ctrlLicenseInfo1
            // 
            this.ctrlLicenseInfo1.Location = new System.Drawing.Point(-4, -2);
            this.ctrlLicenseInfo1.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.ctrlLicenseInfo1.Name = "ctrlLicenseInfo1";
            this.ctrlLicenseInfo1.Size = new System.Drawing.Size(1518, 817);
            this.ctrlLicenseInfo1.TabIndex = 0;
            // 
            // Findpanel
            // 
            this.Findpanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Findpanel.Controls.Add(this.btnSearch);
            this.Findpanel.Controls.Add(this.label1);
            this.Findpanel.Controls.Add(this.tbFindLicense);
            this.Findpanel.Controls.Add(this.cbFindLicense);
            this.Findpanel.Location = new System.Drawing.Point(194, 52);
            this.Findpanel.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Findpanel.Name = "Findpanel";
            this.Findpanel.Size = new System.Drawing.Size(1160, 106);
            this.Findpanel.TabIndex = 22;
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
            this.btnSearch.Location = new System.Drawing.Point(1000, 17);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 73);
            this.btnSearch.TabIndex = 66;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(42, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 30);
            this.label1.TabIndex = 7;
            this.label1.Text = "Find By :";
            // 
            // tbFindLicense
            // 
            this.tbFindLicense.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbFindLicense.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFindLicense.Location = new System.Drawing.Point(520, 42);
            this.tbFindLicense.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tbFindLicense.Name = "tbFindLicense";
            this.tbFindLicense.Size = new System.Drawing.Size(386, 35);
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
            this.cbFindLicense.Location = new System.Drawing.Point(198, 40);
            this.cbFindLicense.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cbFindLicense.Name = "cbFindLicense";
            this.cbFindLicense.Size = new System.Drawing.Size(306, 34);
            this.cbFindLicense.TabIndex = 3;
            // 
            // tabApplicationInfo
            // 
            this.tabApplicationInfo.Controls.Add(this.label3);
            this.tabApplicationInfo.Controls.Add(this.panel2);
            this.tabApplicationInfo.Location = new System.Drawing.Point(8, 39);
            this.tabApplicationInfo.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabApplicationInfo.Name = "tabApplicationInfo";
            this.tabApplicationInfo.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tabApplicationInfo.Size = new System.Drawing.Size(1584, 1118);
            this.tabApplicationInfo.TabIndex = 1;
            this.tabApplicationInfo.Text = "Application New License Info";
            this.tabApplicationInfo.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(356, 75);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(841, 67);
            this.label3.TabIndex = 142;
            this.label3.Text = " Application New License Info";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.ctrlAppNewLicenseInfo1);
            this.panel2.Location = new System.Drawing.Point(36, 200);
            this.panel2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1512, 658);
            this.panel2.TabIndex = 1;
            // 
            // ctrlAppNewLicenseInfo1
            // 
            this.ctrlAppNewLicenseInfo1.Location = new System.Drawing.Point(-2, -2);
            this.ctrlAppNewLicenseInfo1.Margin = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.ctrlAppNewLicenseInfo1.Name = "ctrlAppNewLicenseInfo1";
            this.ctrlAppNewLicenseInfo1.Size = new System.Drawing.Size(1514, 660);
            this.ctrlAppNewLicenseInfo1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(382, 21);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(771, 67);
            this.label2.TabIndex = 142;
            this.label2.Text = "Renew License Application";
            // 
            // lblLicenseInfo
            // 
            this.lblLicenseInfo.AutoSize = true;
            this.lblLicenseInfo.Enabled = false;
            this.lblLicenseInfo.Location = new System.Drawing.Point(380, 1281);
            this.lblLicenseInfo.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblLicenseInfo.Name = "lblLicenseInfo";
            this.lblLicenseInfo.Size = new System.Drawing.Size(198, 25);
            this.lblLicenseInfo.TabIndex = 147;
            this.lblLicenseInfo.TabStop = true;
            this.lblLicenseInfo.Text = "Show Licenses Info";
            this.lblLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLicenseInfo_LinkClicked);
            // 
            // lblLicensesHistory
            // 
            this.lblLicensesHistory.AutoSize = true;
            this.lblLicensesHistory.Enabled = false;
            this.lblLicensesHistory.Location = new System.Drawing.Point(112, 1281);
            this.lblLicensesHistory.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblLicensesHistory.Name = "lblLicensesHistory";
            this.lblLicensesHistory.Size = new System.Drawing.Size(230, 25);
            this.lblLicensesHistory.TabIndex = 146;
            this.lblLicensesHistory.TabStop = true;
            this.lblLicensesHistory.Text = "Show Licenses History";
            this.lblLicensesHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblLicensesHistory_LinkClicked);
            // 
            // btnRenew
            // 
            this.btnRenew.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRenew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRenew.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRenew.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnRenew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRenew.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRenew.ForeColor = System.Drawing.Color.Black;
            this.btnRenew.Image = global::DVLDInterfaceLayer.Properties.Resources.drivers_license2;
            this.btnRenew.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRenew.Location = new System.Drawing.Point(1358, 1281);
            this.btnRenew.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnRenew.Name = "btnRenew";
            this.btnRenew.Size = new System.Drawing.Size(220, 58);
            this.btnRenew.TabIndex = 145;
            this.btnRenew.Text = "      Renew";
            this.btnRenew.UseVisualStyleBackColor = false;
            this.btnRenew.Click += new System.EventHandler(this.btnRenew_Click);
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
            this.btnClose.Location = new System.Drawing.Point(1126, 1281);
            this.btnClose.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(220, 58);
            this.btnClose.TabIndex = 144;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmRenewLocalLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1638, 1373);
            this.Controls.Add(this.lblLicenseInfo);
            this.Controls.Add(this.lblLicensesHistory);
            this.Controls.Add(this.btnRenew);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRenewLocalLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Renew Local Driving License";
            this.tabControl1.ResumeLayout(false);
            this.tabLocalLicenseinfo.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.Findpanel.ResumeLayout(false);
            this.Findpanel.PerformLayout();
            this.tabApplicationInfo.ResumeLayout(false);
            this.tabApplicationInfo.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabLocalLicenseinfo;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Panel panel3;
        private ctrlLicenseInfo ctrlLicenseInfo1;
        private System.Windows.Forms.Panel Findpanel;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbFindLicense;
        private System.Windows.Forms.ComboBox cbFindLicense;
        private System.Windows.Forms.TabPage tabApplicationInfo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel lblLicenseInfo;
        private System.Windows.Forms.LinkLabel lblLicensesHistory;
        private System.Windows.Forms.Button btnRenew;
        private System.Windows.Forms.Button btnClose;
        private ctrlAppNewLicenseInfo ctrlAppNewLicenseInfo1;
    }
}