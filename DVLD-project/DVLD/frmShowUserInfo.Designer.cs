namespace DVLD
{
    partial class frmShowUserInfo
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
            this.ucShowUserInfo1 = new DVLD.ucShowUserInfo();
            this.ucShowPersonDetails1 = new DVLD.ucShowPersonDetails();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ucShowUserInfo1
            // 
            this.ucShowUserInfo1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ucShowUserInfo1.Location = new System.Drawing.Point(227, 426);
            this.ucShowUserInfo1.Name = "ucShowUserInfo1";
            this.ucShowUserInfo1.Size = new System.Drawing.Size(587, 101);
            this.ucShowUserInfo1.TabIndex = 0;
            // 
            // ucShowPersonDetails1
            // 
            this.ucShowPersonDetails1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ucShowPersonDetails1.Location = new System.Drawing.Point(40, 25);
            this.ucShowPersonDetails1.Name = "ucShowPersonDetails1";
            this.ucShowPersonDetails1.Size = new System.Drawing.Size(969, 395);
            this.ucShowPersonDetails1.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(874, 551);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 41);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShowUserInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 604);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucShowPersonDetails1);
            this.Controls.Add(this.ucShowUserInfo1);
            this.Name = "frmShowUserInfo";
            this.Text = "frmShowUserInfo";
            this.Load += new System.EventHandler(this.frmShowUserInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ucShowUserInfo ucShowUserInfo1;
        private ucShowPersonDetails ucShowPersonDetails1;
        private System.Windows.Forms.Button btnClose;
    }
}