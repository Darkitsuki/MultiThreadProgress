namespace MultiThreadProgress
{
    partial class Form2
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
            this.lblNumThreads = new System.Windows.Forms.Label();
            this.txtNumThreads = new System.Windows.Forms.TextBox();
            this.lblIterations = new System.Windows.Forms.Label();
            this.txtIterations = new System.Windows.Forms.TextBox();
            this.btnUnsafe = new System.Windows.Forms.Button();
            this.btnSafe = new System.Windows.Forms.Button();
            this.lblExpected = new System.Windows.Forms.Label();
            this.lblActual = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblNumThreads
            this.lblNumThreads.Location = new System.Drawing.Point(30, 30);
            this.lblNumThreads.Size = new System.Drawing.Size(130, 25);
            this.lblNumThreads.Text = "Số lượng Thread:";
            this.lblNumThreads.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // txtNumThreads
            this.txtNumThreads.Location = new System.Drawing.Point(170, 28);
            this.txtNumThreads.Size = new System.Drawing.Size(150, 27);
            this.txtNumThreads.Text = "10";

            // lblIterations
            this.lblIterations.Location = new System.Drawing.Point(30, 75);
            this.lblIterations.Size = new System.Drawing.Size(130, 25);
            this.lblIterations.Text = "Số lần nạp/rút:";
            this.lblIterations.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // txtIterations
            this.txtIterations.Location = new System.Drawing.Point(170, 73);
            this.txtIterations.Size = new System.Drawing.Size(150, 27);
            this.txtIterations.Text = "100000";

            // btnUnsafe
            this.btnUnsafe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.btnUnsafe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnsafe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUnsafe.ForeColor = System.Drawing.Color.White;
            this.btnUnsafe.Location = new System.Drawing.Point(350, 25);
            this.btnUnsafe.Size = new System.Drawing.Size(180, 35);
            this.btnUnsafe.Text = "Chạy KHÔNG đồng bộ";
            this.btnUnsafe.UseVisualStyleBackColor = false;
            this.btnUnsafe.Click += new System.EventHandler(this.btnUnsafe_Click);

            // btnSafe
            this.btnSafe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(184)))), ((int)(((byte)(92)))));
            this.btnSafe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSafe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSafe.ForeColor = System.Drawing.Color.White;
            this.btnSafe.Location = new System.Drawing.Point(350, 70);
            this.btnSafe.Size = new System.Drawing.Size(180, 35);
            this.btnSafe.Text = "Chạy CÓ đồng bộ (lock)";
            this.btnSafe.UseVisualStyleBackColor = false;
            this.btnSafe.Click += new System.EventHandler(this.btnSafe_Click);

            // lblExpected
            this.lblExpected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblExpected.Location = new System.Drawing.Point(30, 130);
            this.lblExpected.Size = new System.Drawing.Size(500, 25);
            this.lblExpected.Text = "Kết quả mong đợi: 0";

            // lblActual
            this.lblActual.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblActual.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblActual.Location = new System.Drawing.Point(30, 165);
            this.lblActual.Size = new System.Drawing.Size(500, 25);
            this.lblActual.Text = "Kết quả thực tế: 0";

            // lblStatus
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Location = new System.Drawing.Point(30, 210);
            this.lblStatus.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(500, 35);
            this.lblStatus.Text = "Trạng thái: Sẵn sàng";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Form2
            this.ClientSize = new System.Drawing.Size(560, 270);
            this.Controls.Add(this.lblNumThreads);
            this.Controls.Add(this.txtNumThreads);
            this.Controls.Add(this.lblIterations);
            this.Controls.Add(this.txtIterations);
            this.Controls.Add(this.btnUnsafe);
            this.Controls.Add(this.btnSafe);
            this.Controls.Add(this.lblExpected);
            this.Controls.Add(this.lblActual);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài 2: Minh họa Race Condition & Đồng bộ Lock";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNumThreads;
        private System.Windows.Forms.TextBox txtNumThreads;
        private System.Windows.Forms.Label lblIterations;
        private System.Windows.Forms.TextBox txtIterations;
        private System.Windows.Forms.Button btnUnsafe;
        private System.Windows.Forms.Button btnSafe;
        private System.Windows.Forms.Label lblExpected;
        private System.Windows.Forms.Label lblActual;
        private System.Windows.Forms.Label lblStatus;
    }
}