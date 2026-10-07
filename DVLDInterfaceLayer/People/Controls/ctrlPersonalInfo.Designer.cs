namespace DVLDInterfaceLayer
{
    partial class ctrlPersonalInfo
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctrlShowDetails1 = new DVLDInterfaceLayer.ctrlShowDetails();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSearchUser = new System.Windows.Forms.Button();
            this.btnAddPerson = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tbFindPerson = new System.Windows.Forms.TextBox();
            this.cbFindPerson = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlShowDetails1
            // 
            this.ctrlShowDetails1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ctrlShowDetails1.Location = new System.Drawing.Point(3, 88);
            this.ctrlShowDetails1.Margin = new System.Windows.Forms.Padding(5);
            this.ctrlShowDetails1.Name = "ctrlShowDetails1";
            this.ctrlShowDetails1.PersonID = 0;
            this.ctrlShowDetails1.Size = new System.Drawing.Size(638, 293);
            this.ctrlShowDetails1.TabIndex = 10;
            this.ctrlShowDetails1.Load += new System.EventHandler(this.ctrlShowDetails1_Load);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnSearchUser);
            this.panel1.Controls.Add(this.btnAddPerson);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.tbFindPerson);
            this.panel1.Controls.Add(this.cbFindPerson);
            this.panel1.Location = new System.Drawing.Point(5, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(638, 56);
            this.panel1.TabIndex = 11;
            // 
            // btnSearchUser
            // 
            this.btnSearchUser.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSearchUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchUser.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnSearchUser.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnSearchUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchUser.ForeColor = System.Drawing.Color.Black;
            this.btnSearchUser.Image = global::DVLDInterfaceLayer.Properties.Resources.search_user;
            this.btnSearchUser.Location = new System.Drawing.Point(467, 10);
            this.btnSearchUser.Name = "btnSearchUser";
            this.btnSearchUser.Size = new System.Drawing.Size(45, 38);
            this.btnSearchUser.TabIndex = 66;
            this.btnSearchUser.UseVisualStyleBackColor = false;
            this.btnSearchUser.Click += new System.EventHandler(this.btnSearchUser_Click);
            // 
            // btnAddPerson
            // 
            this.btnAddPerson.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddPerson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddPerson.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAddPerson.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.btnAddPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPerson.ForeColor = System.Drawing.Color.Black;
            this.btnAddPerson.Image = global::DVLDInterfaceLayer.Properties.Resources.Add_Person;
            this.btnAddPerson.Location = new System.Drawing.Point(518, 10);
            this.btnAddPerson.Name = "btnAddPerson";
            this.btnAddPerson.Size = new System.Drawing.Size(45, 38);
            this.btnAddPerson.TabIndex = 65;
            this.btnAddPerson.UseVisualStyleBackColor = false;
            this.btnAddPerson.Click += new System.EventHandler(this.btnAddPerson_Click);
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
            // tbFindPerson
            // 
            this.tbFindPerson.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbFindPerson.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFindPerson.Location = new System.Drawing.Point(260, 21);
            this.tbFindPerson.Name = "tbFindPerson";
            this.tbFindPerson.Size = new System.Drawing.Size(194, 21);
            this.tbFindPerson.TabIndex = 6;
            // 
            // cbFindPerson
            // 
            this.cbFindPerson.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbFindPerson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbFindPerson.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbFindPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFindPerson.FormattingEnabled = true;
            this.cbFindPerson.Items.AddRange(new object[] {
            "Person ID",
            "National No."});
            this.cbFindPerson.Location = new System.Drawing.Point(99, 21);
            this.cbFindPerson.Name = "cbFindPerson";
            this.cbFindPerson.Size = new System.Drawing.Size(155, 21);
            this.cbFindPerson.TabIndex = 3;
            this.cbFindPerson.SelectedIndexChanged += new System.EventHandler(this.cbFindPerson_SelectedIndexChanged);
            // 
            // ctrlPersonalInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrlShowDetails1);
            this.Name = "ctrlPersonalInfo";
            this.Size = new System.Drawing.Size(650, 400);
            this.Load += new System.EventHandler(this.ctrlUserPersonalInfo_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlShowDetails ctrlShowDetails1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSearchUser;
        private System.Windows.Forms.Button btnAddPerson;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbFindPerson;
        private System.Windows.Forms.ComboBox cbFindPerson;
    }
}
