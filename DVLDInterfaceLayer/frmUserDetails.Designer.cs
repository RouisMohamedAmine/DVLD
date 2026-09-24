namespace DVLDInterfaceLayer
{
    partial class frmUserDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUserDetails));
            this.ctrlShowUserDetails1 = new DVLDInterfaceLayer.ctrlShowUserDetails();
            this.SuspendLayout();
            // 
            // ctrlShowUserDetails1
            // 
            this.ctrlShowUserDetails1.Location = new System.Drawing.Point(-1, 1);
            this.ctrlShowUserDetails1.Name = "ctrlShowUserDetails1";
            this.ctrlShowUserDetails1.Size = new System.Drawing.Size(637, 398);
            this.ctrlShowUserDetails1.TabIndex = 0;
            // 
            // frmUserDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(635, 407);
            this.Controls.Add(this.ctrlShowUserDetails1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmUserDetails";
            this.Text = "User Details";
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlShowUserDetails ctrlShowUserDetails1;
    }
}