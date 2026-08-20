namespace DVLD
{
    partial class frmLicenseHistory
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.ucDriverLicense1 = new DVLD.ucDriverLicense();
            this.ucShowPersonDetailsWithFilter1 = new DVLD.ucShowPersonDetailsWithFilter();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(312, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "License History ";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(660, 903);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(72, 23);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ucDriverLicense1
            // 
            this.ucDriverLicense1.Location = new System.Drawing.Point(12, 602);
            this.ucDriverLicense1.Name = "ucDriverLicense1";
            this.ucDriverLicense1.Size = new System.Drawing.Size(720, 279);
            this.ucDriverLicense1.TabIndex = 3;
            this.ucDriverLicense1.Load += new System.EventHandler(this.ucDriverLicense1_Load);
            // 
            // ucShowPersonDetailsWithFilter1
            // 
            this.ucShowPersonDetailsWithFilter1.Location = new System.Drawing.Point(12, 74);
            this.ucShowPersonDetailsWithFilter1.Name = "ucShowPersonDetailsWithFilter1";
            this.ucShowPersonDetailsWithFilter1.Size = new System.Drawing.Size(820, 495);
            this.ucShowPersonDetailsWithFilter1.TabIndex = 1;
            // 
            // frmLicenseHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 928);
            this.Controls.Add(this.ucDriverLicense1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucShowPersonDetailsWithFilter1);
            this.Controls.Add(this.label1);
            this.Name = "frmLicenseHistory";
            this.Text = "frmLicenseHistory";
            this.Load += new System.EventHandler(this.frmLicenseHistory_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private ucShowPersonDetailsWithFilter ucShowPersonDetailsWithFilter1;
        private System.Windows.Forms.Button btnClose;
        private ucDriverLicense ucDriverLicense1;
    }
}