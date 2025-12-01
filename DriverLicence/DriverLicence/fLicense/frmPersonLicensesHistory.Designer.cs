namespace DriverLicence.fLicense
{
    partial class frmPersonLicensesHistory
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
            this.btnClose = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.ctrPersonCard1 = new DriverLicence.fPerson.fControl.ctrPersonCard();
            this.ctrPersonLicenseHistory1 = new DriverLicence.fLicense.fControl.ctrPersonLicenseHistory();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(599, 652);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(113, 33);
            this.btnClose.TabIndex = 42;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(186, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(397, 39);
            this.label3.TabIndex = 43;
            this.label3.Text = "Person License History";
            // 
            // ctrPersonCard1
            // 
            this.ctrPersonCard1.Location = new System.Drawing.Point(25, 65);
            this.ctrPersonCard1.Name = "ctrPersonCard1";
            this.ctrPersonCard1.Size = new System.Drawing.Size(721, 258);
            this.ctrPersonCard1.TabIndex = 44;
            // 
            // ctrPersonLicenseHistory1
            // 
            this.ctrPersonLicenseHistory1.Location = new System.Drawing.Point(36, 329);
            this.ctrPersonLicenseHistory1.Name = "ctrPersonLicenseHistory1";
            this.ctrPersonLicenseHistory1.Size = new System.Drawing.Size(700, 317);
            this.ctrPersonLicenseHistory1.TabIndex = 45;
            // 
            // frmPersonLicensesHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(787, 702);
            this.Controls.Add(this.ctrPersonLicenseHistory1);
            this.Controls.Add(this.ctrPersonCard1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnClose);
            this.Name = "frmPersonLicensesHistory";
            this.Text = "frmPersonLicensesHistory";
            this.Load += new System.EventHandler(this.frmPersonLicensesHistory_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label3;
        private fPerson.fControl.ctrPersonCard ctrPersonCard1;
        private fControl.ctrPersonLicenseHistory ctrPersonLicenseHistory1;
    }
}