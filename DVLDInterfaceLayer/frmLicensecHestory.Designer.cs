namespace DVLDInterfaceLayer
{
    partial class frmLicensecHestory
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLicensecHestory));
            this.label2 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.taPersonalInfo = new System.Windows.Forms.TabPage();
            this.ctrlPersonalInfo1 = new DVLDInterfaceLayer.ctrlPersonalInfo();
            this.btnNext = new System.Windows.Forms.Button();
            this.tabLicenses = new System.Windows.Forms.TabPage();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.taLocalLicenses = new System.Windows.Forms.TabPage();
            this.lblLocalLicensesRecords = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAddAppointment = new System.Windows.Forms.Button();
            this.NextLicenseType = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dvgLocalLicenses = new System.Windows.Forms.DataGridView();
            this.tabInternationalLicenses = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dvgInterLicenses = new System.Windows.Forms.DataGridView();
            this.lblIntLicensesRecords = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.taPersonalInfo.SuspendLayout();
            this.tabLicenses.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.taLocalLicenses.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgLocalLicenses)).BeginInit();
            this.tabInternationalLicenses.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgInterLicenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(312, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(247, 34);
            this.label2.TabIndex = 22;
            this.label2.Text = "Licenses History";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.taPersonalInfo);
            this.tabControl1.Controls.Add(this.tabLicenses);
            this.tabControl1.Location = new System.Drawing.Point(2, 94);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(787, 486);
            this.tabControl1.TabIndex = 23;
            // 
            // taPersonalInfo
            // 
            this.taPersonalInfo.Controls.Add(this.ctrlPersonalInfo1);
            this.taPersonalInfo.Controls.Add(this.btnNext);
            this.taPersonalInfo.Location = new System.Drawing.Point(4, 22);
            this.taPersonalInfo.Name = "taPersonalInfo";
            this.taPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.taPersonalInfo.Size = new System.Drawing.Size(779, 460);
            this.taPersonalInfo.TabIndex = 0;
            this.taPersonalInfo.Text = "Personal Info";
            this.taPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // ctrlPersonalInfo1
            // 
            this.ctrlPersonalInfo1.Location = new System.Drawing.Point(90, 16);
            this.ctrlPersonalInfo1.Name = "ctrlPersonalInfo1";
            this.ctrlPersonalInfo1.Size = new System.Drawing.Size(650, 400);
            this.ctrlPersonalInfo1.TabIndex = 67;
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
            this.btnNext.Location = new System.Drawing.Point(623, 418);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(110, 30);
            this.btnNext.TabIndex = 66;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click_1);
            // 
            // tabLicenses
            // 
            this.tabLicenses.Controls.Add(this.tabControl2);
            this.tabLicenses.Location = new System.Drawing.Point(4, 22);
            this.tabLicenses.Name = "tabLicenses";
            this.tabLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.tabLicenses.Size = new System.Drawing.Size(779, 460);
            this.tabLicenses.TabIndex = 1;
            this.tabLicenses.Text = "Licenses";
            this.tabLicenses.UseVisualStyleBackColor = true;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.taLocalLicenses);
            this.tabControl2.Controls.Add(this.tabInternationalLicenses);
            this.tabControl2.Location = new System.Drawing.Point(51, 31);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(706, 394);
            this.tabControl2.TabIndex = 70;
            // 
            // taLocalLicenses
            // 
            this.taLocalLicenses.Controls.Add(this.lblLocalLicensesRecords);
            this.taLocalLicenses.Controls.Add(this.label4);
            this.taLocalLicenses.Controls.Add(this.btnAddAppointment);
            this.taLocalLicenses.Controls.Add(this.NextLicenseType);
            this.taLocalLicenses.Controls.Add(this.panel1);
            this.taLocalLicenses.Location = new System.Drawing.Point(4, 22);
            this.taLocalLicenses.Name = "taLocalLicenses";
            this.taLocalLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.taLocalLicenses.Size = new System.Drawing.Size(698, 368);
            this.taLocalLicenses.TabIndex = 0;
            this.taLocalLicenses.Text = "Local";
            this.taLocalLicenses.UseVisualStyleBackColor = true;
            // 
            // lblLocalLicensesRecords
            // 
            this.lblLocalLicensesRecords.AutoSize = true;
            this.lblLocalLicensesRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocalLicensesRecords.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblLocalLicensesRecords.Location = new System.Drawing.Point(167, 289);
            this.lblLocalLicensesRecords.Name = "lblLocalLicensesRecords";
            this.lblLocalLicensesRecords.Size = new System.Drawing.Size(38, 20);
            this.lblLocalLicensesRecords.TabIndex = 71;
            this.lblLocalLicensesRecords.Text = "N/A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(60, 289);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 20);
            this.label4.TabIndex = 70;
            this.label4.Text = "# Records :";
            // 
            // btnAddAppointment
            // 
            this.btnAddAppointment.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddAppointment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAppointment.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddAppointment.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnAddAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAppointment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddAppointment.ForeColor = System.Drawing.Color.Black;
            this.btnAddAppointment.Image = global::DVLDInterfaceLayer.Properties.Resources.add__1_;
            this.btnAddAppointment.Location = new System.Drawing.Point(723, 26);
            this.btnAddAppointment.Name = "btnAddAppointment";
            this.btnAddAppointment.Size = new System.Drawing.Size(45, 38);
            this.btnAddAppointment.TabIndex = 69;
            this.btnAddAppointment.UseVisualStyleBackColor = false;
            // 
            // NextLicenseType
            // 
            this.NextLicenseType.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.NextLicenseType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NextLicenseType.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.NextLicenseType.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.NextLicenseType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NextLicenseType.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NextLicenseType.ForeColor = System.Drawing.Color.Black;
            this.NextLicenseType.Image = global::DVLDInterfaceLayer.Properties.Resources.next;
            this.NextLicenseType.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.NextLicenseType.Location = new System.Drawing.Point(540, 282);
            this.NextLicenseType.Name = "NextLicenseType";
            this.NextLicenseType.Size = new System.Drawing.Size(110, 30);
            this.NextLicenseType.TabIndex = 66;
            this.NextLicenseType.Text = "Next";
            this.NextLicenseType.UseVisualStyleBackColor = false;
            this.NextLicenseType.Click += new System.EventHandler(this.NextLicenseType_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dvgLocalLicenses);
            this.panel1.Location = new System.Drawing.Point(45, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(605, 222);
            this.panel1.TabIndex = 0;
            // 
            // dvgLocalLicenses
            // 
            this.dvgLocalLicenses.AllowUserToAddRows = false;
            this.dvgLocalLicenses.AllowUserToDeleteRows = false;
            this.dvgLocalLicenses.AllowUserToResizeColumns = false;
            this.dvgLocalLicenses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgLocalLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dvgLocalLicenses.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dvgLocalLicenses.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgLocalLicenses.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgLocalLicenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgLocalLicenses.EnableHeadersVisualStyles = false;
            this.dvgLocalLicenses.Location = new System.Drawing.Point(-1, -1);
            this.dvgLocalLicenses.Name = "dvgLocalLicenses";
            this.dvgLocalLicenses.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgLocalLicenses.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgLocalLicenses.RowHeadersVisible = false;
            this.dvgLocalLicenses.RowHeadersWidth = 40;
            this.dvgLocalLicenses.RowTemplate.Height = 20;
            this.dvgLocalLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgLocalLicenses.Size = new System.Drawing.Size(605, 222);
            this.dvgLocalLicenses.TabIndex = 2;
            // 
            // tabInternationalLicenses
            // 
            this.tabInternationalLicenses.Controls.Add(this.panel2);
            this.tabInternationalLicenses.Controls.Add(this.lblIntLicensesRecords);
            this.tabInternationalLicenses.Controls.Add(this.label3);
            this.tabInternationalLicenses.Location = new System.Drawing.Point(4, 22);
            this.tabInternationalLicenses.Name = "tabInternationalLicenses";
            this.tabInternationalLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.tabInternationalLicenses.Size = new System.Drawing.Size(698, 368);
            this.tabInternationalLicenses.TabIndex = 1;
            this.tabInternationalLicenses.Text = "International";
            this.tabInternationalLicenses.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dvgInterLicenses);
            this.panel2.Location = new System.Drawing.Point(47, 47);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(605, 222);
            this.panel2.TabIndex = 72;
            // 
            // dvgInterLicenses
            // 
            this.dvgInterLicenses.AllowUserToAddRows = false;
            this.dvgInterLicenses.AllowUserToDeleteRows = false;
            this.dvgInterLicenses.AllowUserToResizeColumns = false;
            this.dvgInterLicenses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgInterLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dvgInterLicenses.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dvgInterLicenses.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgInterLicenses.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgInterLicenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dvgInterLicenses.EnableHeadersVisualStyles = false;
            this.dvgInterLicenses.Location = new System.Drawing.Point(-1, -1);
            this.dvgInterLicenses.Name = "dvgInterLicenses";
            this.dvgInterLicenses.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgInterLicenses.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dvgInterLicenses.RowHeadersVisible = false;
            this.dvgInterLicenses.RowHeadersWidth = 40;
            this.dvgInterLicenses.RowTemplate.Height = 20;
            this.dvgInterLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgInterLicenses.Size = new System.Drawing.Size(605, 222);
            this.dvgInterLicenses.TabIndex = 2;
            // 
            // lblIntLicensesRecords
            // 
            this.lblIntLicensesRecords.AutoSize = true;
            this.lblIntLicensesRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIntLicensesRecords.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblIntLicensesRecords.Location = new System.Drawing.Point(169, 299);
            this.lblIntLicensesRecords.Name = "lblIntLicensesRecords";
            this.lblIntLicensesRecords.Size = new System.Drawing.Size(38, 20);
            this.lblIntLicensesRecords.TabIndex = 75;
            this.lblIntLicensesRecords.Text = "N/A";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(62, 299);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 20);
            this.label3.TabIndex = 74;
            this.label3.Text = "# Records :";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLDInterfaceLayer.Properties.Resources.history__2_;
            this.pictureBox1.Location = new System.Drawing.Point(397, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 64);
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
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
            this.btnClose.Location = new System.Drawing.Point(629, 586);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 30);
            this.btnClose.TabIndex = 28;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmLicensecHestory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(791, 628);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLicensecHestory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "License History";
            this.Load += new System.EventHandler(this.frmLicensecHestory_Load);
            this.tabControl1.ResumeLayout(false);
            this.taPersonalInfo.ResumeLayout(false);
            this.tabLicenses.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.taLocalLicenses.ResumeLayout(false);
            this.taLocalLicenses.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgLocalLicenses)).EndInit();
            this.tabInternationalLicenses.ResumeLayout(false);
            this.tabInternationalLicenses.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgInterLicenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage taPersonalInfo;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.TabPage tabLicenses;
        private System.Windows.Forms.Button btnAddAppointment;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dvgLocalLicenses;
        private ctrlPersonalInfo ctrlPersonalInfo1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage taLocalLicenses;
        private System.Windows.Forms.Label lblLocalLicensesRecords;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button NextLicenseType;
        private System.Windows.Forms.TabPage tabInternationalLicenses;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dvgInterLicenses;
        private System.Windows.Forms.Label lblIntLicensesRecords;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnClose;
    }
}