using System;
using System.Threading;
using System.Windows.Forms;

namespace MultiThreadProgress
{
    // Struct chứa các thông số truyền vào cho từng Thread
    public record ThreadParam(ProgressBar ProgressBar, Label LabelPercent, int TotalSteps, int DelayMs);

    public partial class Form1 : Form
    {
        // Biến đếm số lượng luồng đang hoạt động
        private int activeThreads = 0;

        // Cơ chế khóa chống xung đột dữ liệu khi giảm activeThreads
        private readonly object lockObj = new object();

        public Form1()
        {
            // Gọi hàm dựng giao diện chuẩn của Designer
            InitializeComponent();
        }

        /// <summary>
        /// Xử lý sự kiện khi bấm nút Bắt đầu
        /// </summary>
        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            lblStatus.Text = "Trạng thái: Đang chạy...";
            ResetProgress();

            // Đặt tổng số luồng chuẩn bị chạy
            activeThreads = 3;

            // 1. Tạo và chạy Thread 1 (Tốc độ Nhanh: 30ms/bước)
            Thread t1 = new Thread(DoWork) { IsBackground = true };
            t1.Start(new ThreadParam(progressBar1, lblPercent1, 100, 30));

            // 2. Tạo và chạy Thread 2 (Tốc độ Vừa: 50ms/bước)
            Thread t2 = new Thread(DoWork) { IsBackground = true };
            t2.Start(new ThreadParam(progressBar2, lblPercent2, 100, 50));

            // 3. Tạo và chạy Thread 3 (Tốc độ Chậm: 80ms/bước)
            Thread t3 = new Thread(DoWork) { IsBackground = true };
            t3.Start(new ThreadParam(progressBar3, lblPercent3, 100, 80));
        }

        /// <summary>
        /// Hàm đại diện công việc chạy ngầm trong từng Thread phụ
        /// </summary>
        private void DoWork(object? param)
        {
            if (param is not ThreadParam p) return;

            for (int i = 1; i <= p.TotalSteps; i++)
            {
                // Giả lập thời gian xử lý công việc
                Thread.Sleep(p.DelayMs);

                // Tính toán phần trăm
                int percent = (int)((double)i / p.TotalSteps * 100);

                // Cập nhật giao diện an toàn thông qua Invoke
                if (p.ProgressBar.InvokeRequired)
                {
                    p.ProgressBar.Invoke(() =>
                    {
                        p.ProgressBar.Value = percent;
                        p.LabelPercent.Text = $"{percent}%";
                    });
                }
                else
                {
                    p.ProgressBar.Value = percent;
                    p.LabelPercent.Text = $"{percent}%";
                }
            }

            // Gọi hàm báo hoàn thành sau khi chạy hết vòng lặp
            OnThreadCompleted();
        }

        /// <summary>
        /// Xử lý khi một Thread kết thúc
        /// </summary>
        private void OnThreadCompleted()
        {
            lock (lockObj)
            {
                activeThreads--;

                // Khi tất cả 3 luồng đều đã hoàn tất
                if (activeThreads == 0)
                {
                    this.Invoke(() =>
                    {
                        lblStatus.Text = "Trạng thái: Đã hoàn tất tất cả luồng!";
                        btnStart.Enabled = true;
                    });
                }
            }
        }

        /// <summary>
        /// Khôi phục các thanh Progress và Label về 0%
        /// </summary>
        private void ResetProgress()
        {
            progressBar1.Value = 0;
            progressBar2.Value = 0;
            progressBar3.Value = 0;
            lblPercent1.Text = "0%";
            lblPercent2.Text = "0%";
            lblPercent3.Text = "0%";
        }
    }
}