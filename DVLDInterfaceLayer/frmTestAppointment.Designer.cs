namespace DVLDInterfaceLayer
{
    partial class frmTestAppointment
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTestAppointment));
            this.lblTestAppointments = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.taAppilcationInfo = new System.Windows.Forms.TabPage();
            this.btnNext = new System.Windows.Forms.Button();
            this.ctrlApplicationDetails1 = new DVLDInterfaceLayer.ctrlApplicationDetails();
            this.tabAppointments = new System.Windows.Forms.TabPage();
            this.btnAddAppointment = new System.Windows.Forms.Button();
            this.lblPeopleRecords = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dvgAppointments = new System.Windows.Forms.DataGridView();
            this.cmsAppointmentsFeautures = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.RescheduleTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.TakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClose = new System.Windows.Forms.Button();
            this.pbAppointment = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.taAppilcationInfo.SuspendLayout();
            this.tabAppointments.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgAppointments)).BeginInit();
            this.cmsAppointmentsFeautures.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbAppointment)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTestAppointments
            // 
            this.lblTestAppointments.AutoSize = true;
            this.lblTestAppointments.BackColor = System.Drawing.Color.Transparent;
            this.lblTestAppointments.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTestAppointments.ForeColor = System.Drawing.Color.Black;
            this.lblTestAppointments.Location = new System.Drawing.Point(200, 71);
            this.lblTestAppointments.Name = "lblTestAppointments";
            this.lblTestAppointments.Size = new System.Drawing.Size(369, 34);
            this.lblTestAppointments.TabIndex = 20;
            this.lblTestAppointments.Text = "Vision Test Appointments";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.taAppilcationInfo);
            this.tabControl1.Controls.Add(this.tabAppointments);
            this.tabControl1.Location = new System.Drawing.Point(7, 108);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(787, 443);
            this.tabControl1.TabIndex = 21;
            // 
            // taAppilcationInfo
            // 
            this.taAppilcationInfo.Controls.Add(this.btnNext);
            this.taAppilcationInfo.Controls.Add(this.ctrlApplicationDetails1);
            this.taAppilcationInfo.Location = new System.Drawing.Point(4, 22);
            this.taAppilcationInfo.Name = "taAppilcationInfo";
            this.taAppilcationInfo.Padding = new System.Windows.Forms.Padding(3);
            this.taAppilcationInfo.Size = new System.Drawing.Size(779, 417);
            this.taAppilcationInfo.TabIndex = 0;
            this.taAppilcationInfo.Text = "Application Info";
            this.taAppilcationInfo.UseVisualStyleBackColor = true;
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
            this.btnNext.Location = new System.Drawing.Point(660, 379);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(110, 30);
            this.btnNext.TabIndex = 66;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // ctrlApplicationDetails1
            // 
            this.ctrlApplicationDetails1.Location = new System.Drawing.Point(6, 4);
            this.ctrlApplicationDetails1.Name = "ctrlApplicationDetails1";
            this.ctrlApplicationDetails1.Size = new System.Drawing.Size(773, 379);
            this.ctrlApplicationDetails1.TabIndex = 0;
            // 
            // tabAppointments
            // 
            this.tabAppointments.Controls.Add(this.btnAddAppointment);
            this.tabAppointments.Controls.Add(this.lblPeopleRecords);
            this.tabAppointments.Controls.Add(this.label4);
            this.tabAppointments.Controls.Add(this.panel1);
            this.tabAppointments.Location = new System.Drawing.Point(4, 22);
            this.tabAppointments.Name = "tabAppointments";
            this.tabAppointments.Padding = new System.Windows.Forms.Padding(3);
            this.tabAppointments.Size = new System.Drawing.Size(779, 417);
            this.tabAppointments.TabIndex = 1;
            this.tabAppointments.Text = "Appointments";
            this.tabAppointments.UseVisualStyleBackColor = true;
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
            this.btnAddAppointment.Location = new System.Drawing.Point(638, 64);
            this.btnAddAppointment.Name = "btnAddAppointment";
            this.btnAddAppointment.Size = new System.Drawing.Size(45, 38);
            this.btnAddAppointment.TabIndex = 69;
            this.btnAddAppointment.UseVisualStyleBackColor = false;
            this.btnAddAppointment.Click += new System.EventHandler(this.btnAddAppointment_Click);
            // 
            // lblPeopleRecords
            // 
            this.lblPeopleRecords.AutoSize = true;
            this.lblPeopleRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPeopleRecords.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblPeopleRecords.Location = new System.Drawing.Point(181, 351);
            this.lblPeopleRecords.Name = "lblPeopleRecords";
            this.lblPeopleRecords.Size = new System.Drawing.Size(38, 20);
            this.lblPeopleRecords.TabIndex = 67;
            this.lblPeopleRecords.Text = "N/A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(74, 351);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 20);
            this.label4.TabIndex = 66;
            this.label4.Text = "# Records :";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dvgAppointments);
            this.panel1.Location = new System.Drawing.Point(78, 108);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(605, 222);
            this.panel1.TabIndex = 0;
            // 
            // dvgAppointments
            // 
            this.dvgAppointments.AllowUserToAddRows = false;
            this.dvgAppointments.AllowUserToDeleteRows = false;
            this.dvgAppointments.AllowUserToResizeColumns = false;
            this.dvgAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dvgAppointments.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dvgAppointments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dvgAppointments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgAppointments.ContextMenuStrip = this.cmsAppointmentsFeautures;
            this.dvgAppointments.EnableHeadersVisualStyles = false;
            this.dvgAppointments.Location = new System.Drawing.Point(-1, -1);
            this.dvgAppointments.Name = "dvgAppointments";
            this.dvgAppointments.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgAppointments.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgAppointments.RowHeadersVisible = false;
            this.dvgAppointments.RowHeadersWidth = 40;
            this.dvgAppointments.RowTemplate.Height = 20;
            this.dvgAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgAppointments.Size = new System.Drawing.Size(605, 222);
            this.dvgAppointments.TabIndex = 2;
            this.dvgAppointments.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dvgAppointments_CellMouseDown);
            // 
            // cmsAppointmentsFeautures
            // 
            this.cmsAppointmentsFeautures.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.RescheduleTestToolStripMenuItem,
            this.TakeTestToolStripMenuItem});
            this.cmsAppointmentsFeautures.Name = "contextMenuStrip2";
            this.cmsAppointmentsFeautures.Size = new System.Drawing.Size(161, 56);
            // 
            // RescheduleTestToolStripMenuItem
            // 
            this.RescheduleTestToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RescheduleTestToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.time_changes;
            this.RescheduleTestToolStripMenuItem.Name = "RescheduleTestToolStripMenuItem";
            this.RescheduleTestToolStripMenuItem.Size = new System.Drawing.Size(160, 26);
            this.RescheduleTestToolStripMenuItem.Text = " Reschedule";
            this.RescheduleTestToolStripMenuItem.Click += new System.EventHandler(this.RescheduleTestToolStripMenuItem_Click);
            // 
            // TakeTestToolStripMenuItem
            // 
            this.TakeTestToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TakeTestToolStripMenuItem.Image = global::DVLDInterfaceLayer.Properties.Resources.man;
            this.TakeTestToolStripMenuItem.Name = "TakeTestToolStripMenuItem";
            this.TakeTestToolStripMenuItem.Size = new System.Drawing.Size(160, 26);
            this.TakeTestToolStripMenuItem.Text = "Take Test";
            this.TakeTestToolStripMenuItem.Click += new System.EventHandler(this.TakeTestToolStripMenuItem_Click);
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
            this.btnClose.Location = new System.Drawing.Point(671, 551);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 30);
            this.btnClose.TabIndex = 65;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pbAppointment
            // 
            this.pbAppointment.Image = global::DVLDInterfaceLayer.Properties.Resources.eye__1_;
            this.pbAppointment.Location = new System.Drawing.Point(360, 3);
            this.pbAppointment.Name = "pbAppointment";
            this.pbAppointment.Size = new System.Drawing.Size(64, 64);
            this.pbAppointment.TabIndex = 0;
            this.pbAppointment.TabStop = false;
            // 
            // frmTestAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(791, 591);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblTestAppointments);
            this.Controls.Add(this.pbAppointment);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTestAppointment";
            this.Text = "Vision Test Appointments";
            this.Load += new System.EventHandler(this.frmTestAppointment_Load);
            this.tabControl1.ResumeLayout(false);
            this.taAppilcationInfo.ResumeLayout(false);
            this.tabAppointments.ResumeLayout(false);
            this.tabAppointments.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgAppointments)).EndInit();
            this.cmsAppointmentsFeautures.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbAppointment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbAppointment;
        private System.Windows.Forms.Label lblTestAppointments;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage taAppilcationInfo;
        private System.Windows.Forms.Button btnNext;
        private ctrlApplicationDetails ctrlApplicationDetails1;
        private System.Windows.Forms.TabPage tabAppointments;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dvgAppointments;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPeopleRecords;
        private System.Windows.Forms.Button btnAddAppointment;
        private System.Windows.Forms.ContextMenuStrip cmsAppointmentsFeautures;
        private System.Windows.Forms.ToolStripMenuItem RescheduleTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem TakeTestToolStripMenuItem;
    }
}