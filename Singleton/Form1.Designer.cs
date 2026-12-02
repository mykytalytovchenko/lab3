namespace Singleton
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnEmployees = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnEmployees
            // 
            this.btnEmployees.Location = new System.Drawing.Point(117, 91);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new System.Drawing.Size(200, 40);
            this.btnEmployees.TabIndex = 0;
            this.btnEmployees.Text = "Співробітники і зарплата";
            this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
            // 
            // btnLog
            // 
            this.btnLog.Location = new System.Drawing.Point(117, 137);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(200, 40);
            this.btnLog.TabIndex = 1;
            this.btnLog.Text = "Журнал операцій";
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.Location = new System.Drawing.Point(0, 0);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(100, 23);
            this.lblInfo.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(428, 262);
            this.Controls.Add(this.btnEmployees);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.lblInfo);
            this.Name = "Form1";
            this.Text = "Розрахунок заробітної плати";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEmployees;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Label lblInfo;
    }
}
