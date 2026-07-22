using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace MultiThreadProgress
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // --- NÚT CHẠY KHÔNG ĐỒNG BỘ ---
        private void btnUnsafe_Click(object sender, EventArgs e)
        {
            ExecuteTest(isSafe: false);
        }

        // --- NÚT CHẠY CÓ ĐỒNG BỘ (LOCK) ---
        private void btnSafe_Click(object sender, EventArgs e)
        {
            ExecuteTest(isSafe: true);
        }

        private void ExecuteTest(bool isSafe)
        {
            if (!int.TryParse(txtNumThreads.Text, out int numThreads) ||
                !int.TryParse(txtIterations.Text, out int iterations))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Vô hiệu hóa nút trong lúc tính toán
            SetUIEnabled(false);
            lblStatus.Text = isSafe ? "Đang chạy (Có đồng bộ)..." : "Đang chạy (Không đồng bộ)...";

            // Chạy trong 1 Thread phụ để tránh đơ giao diện Form
            Thread mainTestThread = new Thread(() =>
            {
                BankAccount account = new BankAccount();
                List<Thread> threads = new List<Thread>();

                for (int i = 0; i < numThreads; i++)
                {
                    Thread t = new Thread(() =>
                    {
                        if (isSafe)
                            account.DepositAndWithdrawSafe(iterations);
                        else
                            account.DepositAndWithdrawUnsafe(iterations);
                    })
                    { IsBackground = true };

                    threads.Add(t);
                    t.Start();
                }

                // Chờ tất cả các luồng con hoàn thành công việc
                foreach (Thread t in threads)
                {
                    t.Join();
                }

                // Cập nhật kết quả lên giao diện
                this.Invoke(() =>
                {
                    lblExpected.Text = "Kết quả mong đợi: 0";
                    lblActual.Text = $"Kết quả thực tế: {account.Balance}";

                    if (!isSafe && account.Balance != 0)
                    {
                        lblActual.ForeColor = System.Drawing.Color.Red;
                        lblStatus.Text = "Trạng thái: Đã xảy ra xung đột dữ liệu (Race Condition)!";
                    }
                    else
                    {
                        lblActual.ForeColor = System.Drawing.Color.Green;
                        lblStatus.Text = "Trạng thái: Dữ liệu chính xác và an toàn!";
                    }

                    SetUIEnabled(true);
                });
            });

            mainTestThread.IsBackground = true;
            mainTestThread.Start();
        }

        private void SetUIEnabled(bool enabled)
        {
            btnUnsafe.Enabled = enabled;
            btnSafe.Enabled = enabled;
            txtNumThreads.Enabled = enabled;
            txtIterations.Enabled = enabled;
        }
    }
    // Lớp mô phỏng tài khoản tài chính dùng chung
    public class BankAccount
    {
        public long Balance { get; private set; } = 0;
        private readonly object _lockObject = new object();

        // 1. Không dùng lock (Gây ra Race Condition)
        public void DepositAndWithdrawUnsafe(int iterations)
        {
            for (int i = 0; i < iterations; i++)
            {
                Balance++; // Thao tác này không atomic (gồm Read -> Modify -> Write)
                Balance--;
            }
        }

        // 2. Có dùng lock (An toàn luồng)
        public void DepositAndWithdrawSafe(int iterations)
        {
            for (int i = 0; i < iterations; i++)
            {
                lock (_lockObject)
                {
                    Balance++;
                    Balance--;
                }
            }
        }
    }
}