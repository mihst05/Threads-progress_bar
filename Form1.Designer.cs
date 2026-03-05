namespace Laborator_6_threads
{
    partial class Form1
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
            this.thread1_resume = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.progressBar3 = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.thread2_btn = new System.Windows.Forms.Button();
            this.thread3_btn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // thread1_resume
            // 
            this.thread1_resume.Location = new System.Drawing.Point(363, 265);
            this.thread1_resume.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thread1_resume.Name = "thread1_resume";
            this.thread1_resume.Size = new System.Drawing.Size(117, 23);
            this.thread1_resume.TabIndex = 0;
            this.thread1_resume.Text = "Suspended";
            this.thread1_resume.UseVisualStyleBackColor = true;
            this.thread1_resume.Click += new System.EventHandler(this.button1_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(95, 265);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(237, 23);
            this.progressBar1.TabIndex = 1;
            this.progressBar1.Click += new System.EventHandler(this.progressBar1_Click);
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(95, 303);
            this.progressBar2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(237, 23);
            this.progressBar2.TabIndex = 2;
            // 
            // progressBar3
            // 
            this.progressBar3.Location = new System.Drawing.Point(95, 332);
            this.progressBar3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.progressBar3.Name = "progressBar3";
            this.progressBar3.Size = new System.Drawing.Size(237, 23);
            this.progressBar3.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 265);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "thread1";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 303);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 17);
            this.label2.TabIndex = 5;
            this.label2.Text = "thread2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(33, 338);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 17);
            this.label3.TabIndex = 6;
            this.label3.Text = "thread3";
            // 
            // thread2_btn
            // 
            this.thread2_btn.Location = new System.Drawing.Point(363, 299);
            this.thread2_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thread2_btn.Name = "thread2_btn";
            this.thread2_btn.Size = new System.Drawing.Size(117, 23);
            this.thread2_btn.TabIndex = 7;
            this.thread2_btn.Text = "Resume";
            this.thread2_btn.UseVisualStyleBackColor = true;
            this.thread2_btn.Click += new System.EventHandler(this.thread2_btn_Click);
            // 
            // thread3_btn
            // 
            this.thread3_btn.Location = new System.Drawing.Point(363, 331);
            this.thread3_btn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.thread3_btn.Name = "thread3_btn";
            this.thread3_btn.Size = new System.Drawing.Size(117, 23);
            this.thread3_btn.TabIndex = 8;
            this.thread3_btn.Text = "Resume";
            this.thread3_btn.UseVisualStyleBackColor = true;
            this.thread3_btn.Click += new System.EventHandler(this.thread3_btn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.thread3_btn);
            this.Controls.Add(this.thread2_btn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.progressBar3);
            this.Controls.Add(this.progressBar2);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.thread1_resume);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button thread1_resume;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.ProgressBar progressBar3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button thread2_btn;
        private System.Windows.Forms.Button thread3_btn;
    }
}

