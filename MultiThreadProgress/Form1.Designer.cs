namespace MultiThreadProgress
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblThread1 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblPercent1 = new System.Windows.Forms.Label();
            this.lblThread2 = new System.Windows.Forms.Label();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.lblPercent2 = new System.Windows.Forms.Label();
            this.lblThread3 = new System.Windows.Forms.Label();
            this.progressBar3 = new System.Windows.Forms.ProgressBar();
            this.lblPercent3 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Size = new System.Drawing.Size(460, 35);
            this.lblTitle.Text = "MÔ PHỎNG TIẾN TRÌNH ĐA LUỒNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblThread1
            this.lblThread1.Location = new System.Drawing.Point(30, 80);
            this.lblThread1.Size = new System.Drawing.Size(70, 25);
            this.lblThread1.Text = "Thread 1:";
            this.lblThread1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // progressBar1
            this.progressBar1.Location = new System.Drawing.Point(110, 80);
            this.progressBar1.Size = new System.Drawing.Size(290, 25);

            // lblPercent1
            this.lblPercent1.Location = new System.Drawing.Point(410, 80);
            this.lblPercent1.Size = new System.Drawing.Size(50, 25);
            this.lblPercent1.Text = "0%";
            this.lblPercent1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblThread2
            this.lblThread2.Location = new System.Drawing.Point(30, 130);
            this.lblThread2.Size = new System.Drawing.Size(70, 25);
            this.lblThread2.Text = "Thread 2:";
            this.lblThread2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // progressBar2
            this.progressBar2.Location = new System.Drawing.Point(110, 130);
            this.progressBar2.Size = new System.Drawing.Size(290, 25);

            // lblPercent2
            this.lblPercent2.Location = new System.Drawing.Point(410, 130);
            this.lblPercent2.Size = new System.Drawing.Size(50, 25);
            this.lblPercent2.Text = "0%";
            this.lblPercent2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblThread3
            this.lblThread3.Location = new System.Drawing.Point(30, 180);
            this.lblThread3.Size = new System.Drawing.Size(70, 25);
            this.lblThread3.Text = "Thread 3:";
            this.lblThread3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // progressBar3
            this.progressBar3.Location = new System.Drawing.Point(110, 180);
            this.progressBar3.Size = new System.Drawing.Size(290, 25);

            // lblPercent3
            this.lblPercent3.Location = new System.Drawing.Point(410, 180);
            this.lblPercent3.Size = new System.Drawing.Size(50, 25);
            this.lblPercent3.Text = "0%";
            this.lblPercent3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // btnStart
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(180, 230);
            this.btnStart.Size = new System.Drawing.Size(140, 40);
            this.btnStart.Text = "Bắt đầu";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            // lblStatus
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Location = new System.Drawing.Point(20, 295);
            this.lblStatus.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(460, 35);
            this.lblStatus.Text = "Trạng thái: Chưa bắt đầu";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Form1
            this.ClientSize = new System.Drawing.Size(500, 360);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblThread1);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblPercent1);
            this.Controls.Add(this.lblThread2);
            this.Controls.Add(this.progressBar2);
            this.Controls.Add(this.lblPercent2);
            this.Controls.Add(this.lblThread3);
            this.Controls.Add(this.progressBar3);
            this.Controls.Add(this.lblPercent3);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mô phỏng Thread với ProgressBar";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblThread1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblPercent1;
        private System.Windows.Forms.Label lblThread2;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.Label lblPercent2;
        private System.Windows.Forms.Label lblThread3;
        private System.Windows.Forms.ProgressBar progressBar3;
        private System.Windows.Forms.Label lblPercent3;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblStatus;
    }
}