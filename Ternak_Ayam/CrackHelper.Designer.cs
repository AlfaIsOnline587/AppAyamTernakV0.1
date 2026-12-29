namespace Ternak_Ayam
{
    partial class CrackHelper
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
            this.BtnLoginC = new System.Windows.Forms.Button();
            this.BtnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BtnLoginC
            // 
            this.BtnLoginC.Location = new System.Drawing.Point(13, 8);
            this.BtnLoginC.Name = "BtnLoginC";
            this.BtnLoginC.Size = new System.Drawing.Size(109, 24);
            this.BtnLoginC.TabIndex = 0;
            this.BtnLoginC.Text = "LoginAktiv";
            this.BtnLoginC.UseVisualStyleBackColor = true;
            this.BtnLoginC.Click += new System.EventHandler(this.BtnLoginC_Click);
            // 
            // BtnLogout
            // 
            this.BtnLogout.Location = new System.Drawing.Point(129, 9);
            this.BtnLogout.Name = "BtnLogout";
            this.BtnLogout.Size = new System.Drawing.Size(98, 22);
            this.BtnLogout.TabIndex = 1;
            this.BtnLogout.Text = "CLearAkun";
            this.BtnLogout.UseVisualStyleBackColor = true;
            this.BtnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // CrackHelper
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(235, 87);
            this.Controls.Add(this.BtnLogout);
            this.Controls.Add(this.BtnLoginC);
            this.Name = "CrackHelper";
            this.Text = "CrackHelper";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnLoginC;
        private System.Windows.Forms.Button BtnLogout;
    }
}