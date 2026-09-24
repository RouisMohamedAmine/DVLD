namespace DVLDInterfaceLayer
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmsAcountSettings = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmsApplications = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnAccountSettings = new System.Windows.Forms.Button();
            this.btnDrivers = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnManagePeople = new System.Windows.Forms.Button();
            this.btnApplications = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.currentUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.newDrivingLicenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localDrivingLicenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalDrivingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.renewDrivingLicenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.replacementForLostOrDamagedLicenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseDetaineDriverLicenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.retakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localDrivingLivenceApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalDrivingLicenceApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detainLicencesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.managedDetainedLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detainLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageApplicationTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageTestsTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.cmsAcountSettings.SuspendLayout();
            this.cmsApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.btnAccountSettings);
            this.panel1.Controls.Add(this.btnDrivers);
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnManageUsers);
            this.panel1.Controls.Add(this.btnManagePeople);
            this.panel1.Controls.Add(this.btnApplications);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(845, 45);
            this.panel1.TabIndex = 7;
            // 
            // cmsAcountSettings
            // 
            this.cmsAcountSettings.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.cmsAcountSettings.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.signOutToolStripMenuItem});
            this.cmsAcountSettings.Name = "contextMenuStrip1";
            this.cmsAcountSettings.Size = new System.Drawing.Size(215, 112);
            // 
            // cmsApplications
            // 
            this.cmsApplications.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.cmsApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.manageApplicationsToolStripMenuItem,
            this.detainLicencesToolStripMenuItem,
            this.manageApplicationTypesToolStripMenuItem,
            this.manageTestsTypesToolStripMenuItem});
            this.cmsApplications.Name = "cmsApplications";
            this.cmsApplications.Size = new System.Drawing.Size(271, 206);
            // 
            // btnAccountSettings
            // 
            this.btnAccountSettings.ContextMenuStrip = this.cmsAcountSettings;
            this.btnAccountSettings.FlatAppearance.BorderSize = 0;
            this.btnAccountSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccountSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccountSettings.Image = global::DVLDInterfaceLayer.Properties.Resources.account_settings__1_;
            this.btnAccountSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAccountSettings.Location = new System.Drawing.Point(538, 2);
            this.btnAccountSettings.Name = "btnAccountSettings";
            this.btnAccountSettings.Size = new System.Drawing.Size(215, 37);
            this.btnAccountSettings.TabIndex = 4;
            this.btnAccountSettings.Text = "     Account Settings";
            this.btnAccountSettings.UseVisualStyleBackColor = true;
            this.btnAccountSettings.Click += new System.EventHandler(this.btnAccountSettings_Click);
            // 
            // btnDrivers
            // 
            this.btnDrivers.FlatAppearance.BorderSize = 0;
            this.btnDrivers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDrivers.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDrivers.Image = global::DVLDInterfaceLayer.Properties.Resources.license;
            this.btnDrivers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDrivers.Location = new System.Drawing.Point(420, 2);
            this.btnDrivers.Name = "btnDrivers";
            this.btnDrivers.Size = new System.Drawing.Size(126, 37);
            this.btnDrivers.TabIndex = 3;
            this.btnDrivers.Text = "        Drivers";
            this.btnDrivers.UseVisualStyleBackColor = true;
            this.btnDrivers.Click += new System.EventHandler(this.btnDrivers_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Image = global::DVLDInterfaceLayer.Properties.Resources.close4;
            this.btnClose.Location = new System.Drawing.Point(784, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(49, 37);
            this.btnClose.TabIndex = 6;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.FlatAppearance.BorderSize = 0;
            this.btnManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageUsers.Image = global::DVLDInterfaceLayer.Properties.Resources.development1;
            this.btnManageUsers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageUsers.Location = new System.Drawing.Point(302, 3);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(112, 37);
            this.btnManageUsers.TabIndex = 2;
            this.btnManageUsers.Text = "      Users";
            this.btnManageUsers.UseVisualStyleBackColor = true;
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);
            // 
            // btnManagePeople
            // 
            this.btnManagePeople.FlatAppearance.BorderSize = 0;
            this.btnManagePeople.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManagePeople.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManagePeople.Image = global::DVLDInterfaceLayer.Properties.Resources.management2;
            this.btnManagePeople.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManagePeople.Location = new System.Drawing.Point(175, 2);
            this.btnManagePeople.Name = "btnManagePeople";
            this.btnManagePeople.Size = new System.Drawing.Size(121, 37);
            this.btnManagePeople.TabIndex = 1;
            this.btnManagePeople.Text = "        People";
            this.btnManagePeople.UseVisualStyleBackColor = true;
            this.btnManagePeople.Click += new System.EventHandler(this.btnManagePeople_Click);
            // 
            // btnApplications
            // 
            this.btnApplications.FlatAppearance.BorderSize = 0;
            this.btnApplications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplications.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApplications.Image = global::DVLDInterfaceLayer.Properties.Resources.management__1_1;
            this.btnApplications.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnApplications.Location = new System.Drawing.Point(0, 4);
            this.btnApplications.Name = "btnApplications";
            this.btnApplications.Size = new System.Drawing.Size(169, 37);
            this.btnApplications.TabIndex = 0;
            this.btnApplications.Text = "        Applications";
            this.btnApplications.UseVisualStyleBackColor = true;
            this.btnApplications.Click += new System.EventHandler(this.btnApplications_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLDInterfaceLayer.Properties.Resources.Car_driver_simple_flat_icon_vector_illustration__1_1;
            this.pictureBox1.Location = new System.Drawing.Point(241, 66);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(512, 512);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // currentUserToolStripMenuItem
            // 
            this.currentUserToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentUserToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.user__1_3;
            this.currentUserToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.currentUserToolStripMenuItem.Name = "currentUserToolStripMenuItem";
            this.currentUserToolStripMenuItem.Size = new System.Drawing.Size(214, 36);
            this.currentUserToolStripMenuItem.Text = "Current User";
            this.currentUserToolStripMenuItem.Click += new System.EventHandler(this.currentUserToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changePasswordToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.password3;
            this.changePasswordToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(214, 36);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // signOutToolStripMenuItem
            // 
            this.signOutToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signOutToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.logout;
            this.signOutToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            this.signOutToolStripMenuItem.Size = new System.Drawing.Size(214, 36);
            this.signOutToolStripMenuItem.Text = "Sign Out";
            this.signOutToolStripMenuItem.Click += new System.EventHandler(this.signOutToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newDrivingLicenceToolStripMenuItem,
            this.renewDrivingLicenceToolStripMenuItem,
            this.replacementForLostOrDamagedLicenceToolStripMenuItem,
            this.releaseDetaineDriverLicenceToolStripMenuItem,
            this.retakeTestToolStripMenuItem});
            this.toolStripMenuItem2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem2.Image = global::DVLDInterfaceLayer.Properties.Resources.driving_license;
            this.toolStripMenuItem2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(270, 36);
            this.toolStripMenuItem2.Text = " Driving Licences Services";
            // 
            // newDrivingLicenceToolStripMenuItem
            // 
            this.newDrivingLicenceToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localDrivingLicenceToolStripMenuItem,
            this.internationalDrivingToolStripMenuItem});
            this.newDrivingLicenceToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.driving_license__1_;
            this.newDrivingLicenceToolStripMenuItem.Name = "newDrivingLicenceToolStripMenuItem";
            this.newDrivingLicenceToolStripMenuItem.Size = new System.Drawing.Size(376, 36);
            this.newDrivingLicenceToolStripMenuItem.Text = "New Driving Licence";
            // 
            // localDrivingLicenceToolStripMenuItem
            // 
            this.localDrivingLicenceToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.location;
            this.localDrivingLicenceToolStripMenuItem.Name = "localDrivingLicenceToolStripMenuItem";
            this.localDrivingLicenceToolStripMenuItem.Size = new System.Drawing.Size(267, 24);
            this.localDrivingLicenceToolStripMenuItem.Text = "Local Driving Licence";
            this.localDrivingLicenceToolStripMenuItem.Click += new System.EventHandler(this.localDrivingLicenceToolStripMenuItem_Click);
            // 
            // internationalDrivingToolStripMenuItem
            // 
            this.internationalDrivingToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.world;
            this.internationalDrivingToolStripMenuItem.Name = "internationalDrivingToolStripMenuItem";
            this.internationalDrivingToolStripMenuItem.Size = new System.Drawing.Size(267, 24);
            this.internationalDrivingToolStripMenuItem.Text = "Internationa Driving Licencel";
            this.internationalDrivingToolStripMenuItem.Click += new System.EventHandler(this.internationalDrivingToolStripMenuItem_Click);
            // 
            // renewDrivingLicenceToolStripMenuItem
            // 
            this.renewDrivingLicenceToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.driving_license__2_;
            this.renewDrivingLicenceToolStripMenuItem.Name = "renewDrivingLicenceToolStripMenuItem";
            this.renewDrivingLicenceToolStripMenuItem.Size = new System.Drawing.Size(362, 24);
            this.renewDrivingLicenceToolStripMenuItem.Text = "Renew Driving Licence";
            this.renewDrivingLicenceToolStripMenuItem.Click += new System.EventHandler(this.renewDrivingLicenceToolStripMenuItem_Click);
            // 
            // replacementForLostOrDamagedLicenceToolStripMenuItem
            // 
            this.replacementForLostOrDamagedLicenceToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.driving;
            this.replacementForLostOrDamagedLicenceToolStripMenuItem.Name = "replacementForLostOrDamagedLicenceToolStripMenuItem";
            this.replacementForLostOrDamagedLicenceToolStripMenuItem.Size = new System.Drawing.Size(362, 24);
            this.replacementForLostOrDamagedLicenceToolStripMenuItem.Text = "Replacement For Lost or Damaged Licence";
            this.replacementForLostOrDamagedLicenceToolStripMenuItem.Click += new System.EventHandler(this.replacementForLostOrDamagedLicenceToolStripMenuItem_Click);
            // 
            // releaseDetaineDriverLicenceToolStripMenuItem
            // 
            this.releaseDetaineDriverLicenceToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.handcuffs1;
            this.releaseDetaineDriverLicenceToolStripMenuItem.Name = "releaseDetaineDriverLicenceToolStripMenuItem";
            this.releaseDetaineDriverLicenceToolStripMenuItem.Size = new System.Drawing.Size(362, 24);
            this.releaseDetaineDriverLicenceToolStripMenuItem.Text = "Release Detaine Driving Licence";
            this.releaseDetaineDriverLicenceToolStripMenuItem.Click += new System.EventHandler(this.releaseDetaineDriverLicenceToolStripMenuItem_Click);
            // 
            // retakeTestToolStripMenuItem
            // 
            this.retakeTestToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.driving_school;
            this.retakeTestToolStripMenuItem.Name = "retakeTestToolStripMenuItem";
            this.retakeTestToolStripMenuItem.Size = new System.Drawing.Size(376, 36);
            this.retakeTestToolStripMenuItem.Text = "Retake Test";
            this.retakeTestToolStripMenuItem.Click += new System.EventHandler(this.retakeTestToolStripMenuItem_Click);
            // 
            // manageApplicationsToolStripMenuItem
            // 
            this.manageApplicationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localDrivingLivenceApplicationsToolStripMenuItem,
            this.internationalDrivingLicenceApplicationsToolStripMenuItem});
            this.manageApplicationsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageApplicationsToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.resume__1_;
            this.manageApplicationsToolStripMenuItem.Name = "manageApplicationsToolStripMenuItem";
            this.manageApplicationsToolStripMenuItem.Size = new System.Drawing.Size(270, 36);
            this.manageApplicationsToolStripMenuItem.Text = "Manage Applications";
            // 
            // localDrivingLivenceApplicationsToolStripMenuItem
            // 
            this.localDrivingLivenceApplicationsToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.drivers_license1;
            this.localDrivingLivenceApplicationsToolStripMenuItem.Name = "localDrivingLivenceApplicationsToolStripMenuItem";
            this.localDrivingLivenceApplicationsToolStripMenuItem.Size = new System.Drawing.Size(358, 24);
            this.localDrivingLivenceApplicationsToolStripMenuItem.Text = "Local Driving Livence Applications";
            this.localDrivingLivenceApplicationsToolStripMenuItem.Click += new System.EventHandler(this.localDrivingLivenceApplicationsToolStripMenuItem_Click);
            // 
            // internationalDrivingLicenceApplicationsToolStripMenuItem
            // 
            this.internationalDrivingLicenceApplicationsToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.world1;
            this.internationalDrivingLicenceApplicationsToolStripMenuItem.Name = "internationalDrivingLicenceApplicationsToolStripMenuItem";
            this.internationalDrivingLicenceApplicationsToolStripMenuItem.Size = new System.Drawing.Size(358, 24);
            this.internationalDrivingLicenceApplicationsToolStripMenuItem.Text = "International Driving Licence Applications ";
            this.internationalDrivingLicenceApplicationsToolStripMenuItem.Click += new System.EventHandler(this.internationalDrivingLicenceApplicationsToolStripMenuItem_Click);
            // 
            // detainLicencesToolStripMenuItem
            // 
            this.detainLicencesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.managedDetainedLicensesToolStripMenuItem,
            this.detainLicenseToolStripMenuItem,
            this.releaseLicenseToolStripMenuItem});
            this.detainLicencesToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.detainLicencesToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.handcuffs;
            this.detainLicencesToolStripMenuItem.Name = "detainLicencesToolStripMenuItem";
            this.detainLicencesToolStripMenuItem.Size = new System.Drawing.Size(270, 36);
            this.detainLicencesToolStripMenuItem.Text = "Detain Licences";
            // 
            // managedDetainedLicensesToolStripMenuItem
            // 
            this.managedDetainedLicensesToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.handcuffs;
            this.managedDetainedLicensesToolStripMenuItem.Name = "managedDetainedLicensesToolStripMenuItem";
            this.managedDetainedLicensesToolStripMenuItem.Size = new System.Drawing.Size(269, 36);
            this.managedDetainedLicensesToolStripMenuItem.Text = "Manage Detained Licenses";
            this.managedDetainedLicensesToolStripMenuItem.Click += new System.EventHandler(this.managedDetainedLicensesToolStripMenuItem_Click);
            // 
            // detainLicenseToolStripMenuItem
            // 
            this.detainLicenseToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.handcuffs;
            this.detainLicenseToolStripMenuItem.Name = "detainLicenseToolStripMenuItem";
            this.detainLicenseToolStripMenuItem.Size = new System.Drawing.Size(269, 36);
            this.detainLicenseToolStripMenuItem.Text = "Detain License";
            this.detainLicenseToolStripMenuItem.Click += new System.EventHandler(this.detainLicenseToolStripMenuItem_Click);
            // 
            // releaseLicenseToolStripMenuItem
            // 
            this.releaseLicenseToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.freedom;
            this.releaseLicenseToolStripMenuItem.Name = "releaseLicenseToolStripMenuItem";
            this.releaseLicenseToolStripMenuItem.Size = new System.Drawing.Size(269, 36);
            this.releaseLicenseToolStripMenuItem.Text = "Release License";
            this.releaseLicenseToolStripMenuItem.Click += new System.EventHandler(this.releaseLicenseToolStripMenuItem_Click);
            // 
            // manageApplicationTypesToolStripMenuItem
            // 
            this.manageApplicationTypesToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageApplicationTypesToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.application__1_;
            this.manageApplicationTypesToolStripMenuItem.Name = "manageApplicationTypesToolStripMenuItem";
            this.manageApplicationTypesToolStripMenuItem.Size = new System.Drawing.Size(270, 36);
            this.manageApplicationTypesToolStripMenuItem.Text = " Manage Application Types";
            this.manageApplicationTypesToolStripMenuItem.Click += new System.EventHandler(this.manageApplicationTypesToolStripMenuItem_Click);
            // 
            // manageTestsTypesToolStripMenuItem
            // 
            this.manageTestsTypesToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageTestsTypesToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.exam;
            this.manageTestsTypesToolStripMenuItem.Name = "manageTestsTypesToolStripMenuItem";
            this.manageTestsTypesToolStripMenuItem.Size = new System.Drawing.Size(270, 36);
            this.manageTestsTypesToolStripMenuItem.Text = "Manage Test Types";
            this.manageTestsTypesToolStripMenuItem.Click += new System.EventHandler(this.manageTestsTypesToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(845, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Resize += new System.EventHandler(this.frmMain_Resize);
            this.panel1.ResumeLayout(false);
            this.cmsAcountSettings.ResumeLayout(false);
            this.cmsApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnApplications;
        private System.Windows.Forms.Button btnManagePeople;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnDrivers;
        private System.Windows.Forms.Button btnAccountSettings;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ContextMenuStrip cmsAcountSettings;
        private System.Windows.Forms.ToolStripMenuItem currentUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsApplications;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicencesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageTestsTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDrivingLicenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem renewDrivingLicenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem replacementForLostOrDamagedLicenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseDetaineDriverLicenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem retakeTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localDrivingLicenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalDrivingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localDrivingLivenceApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalDrivingLicenceApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem managedDetainedLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseLicenseToolStripMenuItem;
    }
}