namespace My_DVLD_Project.Tests
{
    partial class frmscheduleTest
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
            this.button1 = new System.Windows.Forms.Button();
            this.ctrlSeheduleTest1 = new My_DVLD_Project.Tests.Controls.ctrlSeheduleTest();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button1.Image = global::My_DVLD_Project.Properties.Resources.Close_32;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(193, 727);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(146, 42);
            this.button1.TabIndex = 1;
            this.button1.Text = "Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ctrlSeheduleTest1
            // 
            this.ctrlSeheduleTest1.BackColor = System.Drawing.Color.White;
            this.ctrlSeheduleTest1.Location = new System.Drawing.Point(12, 12);
            this.ctrlSeheduleTest1.Name = "ctrlSeheduleTest1";
            this.ctrlSeheduleTest1.Size = new System.Drawing.Size(532, 719);
            this.ctrlSeheduleTest1.TabIndex = 0;
            this.ctrlSeheduleTest1.TestTypeID = Business_Layer.clsTestType.enTestType.VisionTest;
            this.ctrlSeheduleTest1.Load += new System.EventHandler(this.ctrlSeheduleTest1_Load);
            // 
            // frmscheduleTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(546, 781);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ctrlSeheduleTest1);
            this.Name = "frmscheduleTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "scheduleTest";
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.ctrlSeheduleTest ctrlSeheduleTest1;
        private System.Windows.Forms.Button button1;
    }
}