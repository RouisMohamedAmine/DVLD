namespace DVLDInterfaceLayer
{
    partial class frmAddEditUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditUser));
            this.lblModeName = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPersonalinfo = new System.Windows.Forms.TabPage();
            this.lblEditPerson = new System.Windows.Forms.LinkLabel();
            this.ctrlUserPersonalInfo1 = new DVLDInterfaceLayer.ctrlPersonalInfo();
            this.btnNext = new System.Windows.Forms.Button();
            this.tabLogininfo = new System.Windows.Forms.TabPage();
            this.pbShowConfirmPassword = new System.Windows.Forms.PictureBox();
            this.pbShowPassword = new System.Windows.Forms.PictureBox();
            this.tbUserName = new System.Windows.Forms.TextBox();
            this.cbIsActive = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.tbConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPersonalinfo.SuspendLayout();
            this.tabLogininfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowConfirmPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblModeName
            // 
            this.lblModeName.AutoSize = true;
            this.lblModeName.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModeName.Location = new System.Drawing.Point(468, 42);
            this.lblModeName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblModeName.Name = "lblModeName";
            this.lblModeName.Size = new System.Drawing.Size(509, 81);
            this.lblModeName.TabIndex = 2;
            this.lblModeName.Text = "Add New User";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPersonalinfo);
            this.tabControl1.Controls.Add(this.tabLogininfo);
            this.tabControl1.Location = new System.Drawing.Point(24, 113);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(6);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1374, 925);
            this.tabControl1.TabIndex = 4;
            // 
            // tabPersonalinfo
            // 
            this.tabPersonalinfo.Controls.Add(this.lblEditPerson);
            this.tabPersonalinfo.Controls.Add(this.ctrlUserPersonalInfo1);
            this.tabPersonalinfo.Controls.Add(this.btnNext);
            this.tabPersonalinfo.Location = new System.Drawing.Point(8, 39);
            this.tabPersonalinfo.Margin = new System.Windows.Forms.Padding(6);
            this.tabPersonalinfo.Name = "tabPersonalinfo";
            this.tabPersonalinfo.Padding = new System.Windows.Forms.Padding(6);
            this.tabPersonalinfo.Size = new System.Drawing.Size(1358, 878);
            this.tabPersonalinfo.TabIndex = 0;
            this.tabPersonalinfo.Text = "Personal Info";
            this.tabPersonalinfo.UseVisualStyleBackColor = true;
            // 
            // lblEditPerson
            // 
            this.lblEditPerson.AutoSize = true;
            this.lblEditPerson.Location = new System.Drawing.Point(1006, 175);
            this.lblEditPerson.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEditPerson.Name = "lblEditPerson";
            this.lblEditPerson.Size = new System.Drawing.Size(129, 25);
            this.lblEditPerson.TabIndex = 66;
            this.lblEditPerson.TabStop = true;
            this.lblEditPerson.Text = "Edit Person ";
            this.lblEditPerson.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblEditPerson_LinkClicked);
            // 
            // ctrlUserPersonalInfo1
            // 
            this.ctrlUserPersonalInfo1.Location = new System.Drawing.Point(0, 0);
            this.ctrlUserPersonalInfo1.Margin = new System.Windows.Forms.Padding(12);
            this.ctrlUserPersonalInfo1.Name = "ctrlUserPersonalInfo1";
            this.ctrlUserPersonalInfo1.SelectedPersonID = 0;
            this.ctrlUserPersonalInfo1.Size = new System.Drawing.Size(1358, 790);
            this.ctrlUserPersonalInfo1.TabIndex = 0;
            this.ctrlUserPersonalInfo1.Load += new System.EventHandler(this.ctrlUserPersonalInfo1_Load);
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
            this.btnNext.Location = new System.Drawing.Point(1072, 790);
            this.btnNext.Margin = new System.Windows.Forms.Padding(6);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(220, 58);
            this.btnNext.TabIndex = 65;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tabLogininfo
            // 
            this.tabLogininfo.Controls.Add(this.pbShowConfirmPassword);
            this.tabLogininfo.Controls.Add(this.pbShowPassword);
            this.tabLogininfo.Controls.Add(this.tbUserName);
            this.tabLogininfo.Controls.Add(this.cbIsActive);
            this.tabLogininfo.Controls.Add(this.label5);
            this.tabLogininfo.Controls.Add(this.lblUserID);
            this.tabLogininfo.Controls.Add(this.label4);
            this.tabLogininfo.Controls.Add(this.tbPassword);
            this.tabLogininfo.Controls.Add(this.tbConfirmPassword);
            this.tabLogininfo.Controls.Add(this.lblConfirmPassword);
            this.tabLogininfo.Controls.Add(this.lblPassword);
            this.tabLogininfo.Controls.Add(this.pictureBox4);
            this.tabLogininfo.Controls.Add(this.pictureBox2);
            this.tabLogininfo.Controls.Add(this.pictureBox1);
            this.tabLogininfo.Controls.Add(this.pictureBox3);
            this.tabLogininfo.Location = new System.Drawing.Point(8, 39);
            this.tabLogininfo.Margin = new System.Windows.Forms.Padding(6);
            this.tabLogininfo.Name = "tabLogininfo";
            this.tabLogininfo.Padding = new System.Windows.Forms.Padding(6);
            this.tabLogininfo.Size = new System.Drawing.Size(1358, 878);
            this.tabLogininfo.TabIndex = 1;
            this.tabLogininfo.Text = "Login Info";
            this.tabLogininfo.UseVisualStyleBackColor = true;
            // 
            // pbShowConfirmPassword
            // 
            this.pbShowConfirmPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbShowConfirmPassword.Image = global::DVLDInterfaceLayer.Properties.Resources.eye;
            this.pbShowConfirmPassword.Location = new System.Drawing.Point(902, 515);
            this.pbShowConfirmPassword.Margin = new System.Windows.Forms.Padding(6);
            this.pbShowConfirmPassword.Name = "pbShowConfirmPassword";
            this.pbShowConfirmPassword.Size = new System.Drawing.Size(32, 31);
            this.pbShowConfirmPassword.TabIndex = 81;
            this.pbShowConfirmPassword.TabStop = false;
            this.pbShowConfirmPassword.Click += new System.EventHandler(this.pbShowConfirmPassword_Click);
            // 
            // pbShowPassword
            // 
            this.pbShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbShowPassword.Image = global::DVLDInterfaceLayer.Properties.Resources.eye;
            this.pbShowPassword.Location = new System.Drawing.Point(902, 403);
            this.pbShowPassword.Margin = new System.Windows.Forms.Padding(6);
            this.pbShowPassword.Name = "pbShowPassword";
            this.pbShowPassword.Size = new System.Drawing.Size(32, 31);
            this.pbShowPassword.TabIndex = 80;
            this.pbShowPassword.TabStop = false;
            this.pbShowPassword.Click += new System.EventHandler(this.pbShowPassword_Click);
            // 
            // tbUserName
            // 
            this.tbUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbUserName.Location = new System.Drawing.Point(528, 294);
            this.tbUserName.Margin = new System.Windows.Forms.Padding(4);
            this.tbUserName.Name = "tbUserName";
            this.tbUserName.Size = new System.Drawing.Size(406, 31);
            this.tbUserName.TabIndex = 75;
            this.tbUserName.Validating += new System.ComponentModel.CancelEventHandler(this.tbUserName_Validating);
            // 
            // cbIsActive
            // 
            this.cbIsActive.AutoSize = true;
            this.cbIsActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIsActive.Location = new System.Drawing.Point(530, 658);
            this.cbIsActive.Margin = new System.Windows.Forms.Padding(6);
            this.cbIsActive.Name = "cbIsActive";
            this.cbIsActive.Size = new System.Drawing.Size(318, 67);
            this.cbIsActive.TabIndex = 74;
            this.cbIsActive.Text = "Is Active ?";
            this.cbIsActive.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label5.Location = new System.Drawing.Point(114, 287);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(249, 49);
            this.label5.TabIndex = 71;
            this.label5.Text = "Username :";
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserID.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblUserID.Location = new System.Drawing.Point(522, 181);
            this.lblUserID.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(90, 37);
            this.lblUserID.TabIndex = 65;
            this.lblUserID.Text = "[N/A]";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Location = new System.Drawing.Point(110, 175);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(194, 49);
            this.label4.TabIndex = 69;
            this.label4.Text = "User ID :";
            // 
            // tbPassword
            // 
            this.tbPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPassword.Location = new System.Drawing.Point(530, 402);
            this.tbPassword.Margin = new System.Windows.Forms.Padding(6);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.Size = new System.Drawing.Size(406, 31);
            this.tbPassword.TabIndex = 67;
            this.tbPassword.UseSystemPasswordChar = true;
            this.tbPassword.Validating += new System.ComponentModel.CancelEventHandler(this.tbPassword_Validating);
            // 
            // tbConfirmPassword
            // 
            this.tbConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbConfirmPassword.Location = new System.Drawing.Point(530, 515);
            this.tbConfirmPassword.Margin = new System.Windows.Forms.Padding(6);
            this.tbConfirmPassword.Name = "tbConfirmPassword";
            this.tbConfirmPassword.Size = new System.Drawing.Size(406, 31);
            this.tbConfirmPassword.TabIndex = 66;
            this.tbConfirmPassword.UseSystemPasswordChar = true;
            this.tbConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.tbConfirmPassword_Validating);
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmPassword.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConfirmPassword.Location = new System.Drawing.Point(104, 506);
            this.lblConfirmPassword.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(419, 49);
            this.lblConfirmPassword.TabIndex = 65;
            this.lblConfirmPassword.Text = "Confirm Password :";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassword.Location = new System.Drawing.Point(104, 392);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(258, 49);
            this.lblPassword.TabIndex = 65;
            this.lblPassword.Text = " Password :";
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::DVLDInterfaceLayer.Properties.Resources.user__1_2;
            this.pictureBox4.Location = new System.Drawing.Point(40, 275);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(64, 62);
            this.pictureBox4.TabIndex = 72;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DVLDInterfaceLayer.Properties.Resources.id_card;
            this.pictureBox2.Location = new System.Drawing.Point(40, 173);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(64, 62);
            this.pictureBox2.TabIndex = 70;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLDInterfaceLayer.Properties.Resources.password1;
            this.pictureBox1.Location = new System.Drawing.Point(40, 490);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 62);
            this.pictureBox1.TabIndex = 68;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::DVLDInterfaceLayer.Properties.Resources.password1;
            this.pictureBox3.Location = new System.Drawing.Point(40, 377);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(64, 62);
            this.pictureBox3.TabIndex = 65;
            this.pictureBox3.TabStop = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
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
            this.btnClose.Location = new System.Drawing.Point(1178, 1063);
            this.btnClose.Margin = new System.Windows.Forms.Padding(6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(220, 58);
            this.btnClose.TabIndex = 64;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click_1);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Enabled = false;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Image = global::DVLDInterfaceLayer.Properties.Resources.diskette__1_;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(946, 1063);
            this.btnSave.Margin = new System.Windows.Forms.Padding(6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(220, 58);
            this.btnSave.TabIndex = 63;
            this.btnSave.Text = "  Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmAddEditUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1426, 1137);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblModeName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddEditUser";
            this.Text = "Add/Edit User";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAddEditUser_FormClosing);
            this.Load += new System.EventHandler(this.frmAddEditUser_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPersonalinfo.ResumeLayout(false);
            this.tabPersonalinfo.PerformLayout();
            this.tabLogininfo.ResumeLayout(false);
            this.tabLogininfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowConfirmPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShowPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblModeName;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPersonalinfo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.LinkLabel lblEditPerson;
        private System.Windows.Forms.TabPage tabLogininfo;
        private System.Windows.Forms.CheckBox cbIsActive;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox tbPassword;
        private System.Windows.Forms.TextBox tbConfirmPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox tbUserName;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private ctrlPersonalInfo ctrlUserPersonalInfo1;
        private System.Windows.Forms.PictureBox pbShowConfirmPassword;
        private System.Windows.Forms.PictureBox pbShowPassword;
    }
}