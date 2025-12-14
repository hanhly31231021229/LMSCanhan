using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.Globalization;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LMSCanhan
{
    public partial class FormUser : Form
    {
        // Cấu trúc lưu thông tin nhiệt độ và thời điểm cập nhật
        private struct WeatherData
        {
            public double Temperature;
            public DateTime UpdateTime;
        }

        private const string DB_FILE = "weather_alert.db";

        // Timer của WinForms, dùng để kiểm tra dữ liệu mới từ Admin mỗi giây
        private readonly System.Windows.Forms.Timer pollingTimer = new System.Windows.Forms.Timer();

        private double lastKnownTemp = double.NaN;
        // Dùng giá trị mặc định này để đảm bảo lần đọc đầu tiên luôn xảy ra
        private DateTime lastKnownUpdateTime = DateTime.MinValue;
        // Lưu lại màu hiện tại để xác định khi trạng thái thay đổi
        private Color lastKnownColor = Color.Empty;

        public FormUser()
        {
            InitializeComponent();
            this.Text = "App 2 (User) - Cảnh báo Thời tiết";

            // Kiểm tra DB mỗi 1 giây để phát hiện thay đổi từ Admin
            pollingTimer.Interval = 1000;
            pollingTimer.Tick += PollingTimer_Tick;
            this.Load += FormUser_Load;
        }

        private void FormUser_Load(object sender, EventArgs e)
        {
            // BẮT BUỘC: Đợi Admin gửi tín hiệu sẵn sàng trước khi bắt đầu
            // Chạy trong Task riêng để không làm treo giao diện chính
            Task.Run(() =>
            {
                // Chờ Admin cập nhật dữ liệu lần đầu và gửi tín hiệu
                Program.AdminReadySignal.WaitOne();

                // Khi Admin sẵn sàng, khởi chạy Timer trên luồng giao diện
                if (this.IsHandleCreated)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        pollingTimer.Start();
                    });
                }
            });
        }

        private async void PollingTimer_Tick(object sender, EventArgs e)
        {
            // Mỗi chu kỳ sẽ đọc dữ liệu mới nhất từ CSDL
            await CheckForUpdatesAsync();
            lblLastCheck.Text = $"Lần kiểm tra cuối: {DateTime.Now:HH:mm:ss}";
        }

        private async Task CheckForUpdatesAsync()
        {
            // Dừng timer tạm thời để tránh kiểm tra chồng lặp
            pollingTimer.Stop();

            WeatherData data = GetLatestWeather();
            double currentTemp = data.Temperature;
            DateTime currentUpdateTime = data.UpdateTime;

            if (double.IsNaN(currentTemp))
            {
                // Chưa có dữ liệu nào trong DB từ Admin
                lblAlert.Text = "Chưa có dữ liệu Admin.";
                lblAlert.BackColor = Color.FromArgb(50, 60, 80); // Màu nền chờ
                lblAlert.ForeColor = Color.White;

                // Khởi động lại timer rồi kết thúc
                pollingTimer.Start();
                return;
            }

            // --------------------------------------------------------
            // So sánh thời gian cập nhật: chỉ xử lý nếu dữ liệu mới hơn
            // --------------------------------------------------------
            if (currentUpdateTime > lastKnownUpdateTime)
            {
                // Dữ liệu từ Admin đã thay đổi, bắt đầu cập nhật hiển thị

                // 1. Xác định mức cảnh báo dựa trên giá trị nhiệt độ
                string alertMessage;
                Color alertColor;
                bool isExtreme = false;

                if (currentTemp >= 35)
                {
                    alertMessage = $"🔥 CẢNH BÁO NÓNG GẮT: {currentTemp:0.0}°C";
                    alertColor = Color.FromArgb(220, 50, 50); // Đỏ đậm (nóng)
                    isExtreme = true;
                }
                else if (currentTemp <= 15)
                {
                    alertMessage = $"❄️ CẢNH BÁO LẠNH: {currentTemp:0.0}°C";
                    alertColor = Color.FromArgb(50, 100, 220); // Xanh đậm (lạnh)
                    isExtreme = true;
                }
                else
                {
                    // Nhiệt độ trong ngưỡng an toàn
                    alertMessage = $"Nhiệt độ hiện tại: {currentTemp:0.0}°C";
                    alertColor = Color.FromArgb(50, 180, 50); // Xanh lá (ổn định)
                }

                // 2. Kiểm tra xem trạng thái cảnh báo có thay đổi không
                bool stateChanged = lastKnownColor != Color.Empty && alertColor.ToArgb() != lastKnownColor.ToArgb();

                // 3. Lưu lại giá trị mới nhất
                lastKnownTemp = currentTemp;
                lastKnownUpdateTime = currentUpdateTime;

                // 4. Chỉ phát âm thanh khi có sự thay đổi hoặc lần đầu nhận dữ liệu
                if (stateChanged || lastKnownColor == Color.Empty)
                {
                    if (stateChanged)
                    {
                        SystemSounds.Exclamation.Play();
                    }

                    // Cập nhật màu nền và chữ cho nhãn cảnh báo
                    lblAlert.BackColor = alertColor;
                    lblAlert.ForeColor = Color.White;
                    lastKnownColor = alertColor;
                }

                // 5. Luôn cập nhật nội dung hiển thị mới nhất
                lblAlert.Text = alertMessage;
                lblAlertTime.Text = $"Cập nhật lúc: {currentUpdateTime:HH:mm:ss}";
            }
            // Nếu không có dữ liệu mới hơn thì bỏ qua

            // Bắt đầu lại timer sau khi hoàn tất kiểm tra
            pollingTimer.Start();
        }

        // Hàm đọc dữ liệu thời tiết mới nhất từ CSDL
        // Dùng GetDouble để tránh lỗi định dạng khi đọc giá trị thực
        private WeatherData GetLatestWeather()
        {
            try
            {
                var cs = new SqliteConnectionStringBuilder { DataSource = DB_FILE }.ToString();
                using var conn = new SqliteConnection(cs);
                conn.Open();

                // Lấy cặp giá trị: Nhiệt độ và Thời gian cập nhật
                using var cmd = new SqliteCommand("SELECT Temperature, UpdateTime FROM CurrentWeather WHERE Id = 1", conn);
                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Đọc dữ liệu chính xác dưới dạng số thực
                    double temp = reader.GetDouble(0);

                    DateTime updateTime = DateTime.MinValue;
                    // Cố gắng chuyển chuỗi thời gian thành DateTime
                    if (!reader.IsDBNull(1) && DateTime.TryParse(reader.GetString(1), out updateTime))
                    {
                        return new WeatherData { Temperature = temp, UpdateTime = updateTime };
                    }

                    // Nếu không đọc được thời gian, trả lại chỉ nhiệt độ
                    return new WeatherData { Temperature = temp, UpdateTime = DateTime.MinValue };
                }

                // Không có dữ liệu trong bảng
                return new WeatherData { Temperature = double.NaN, UpdateTime = DateTime.MinValue };
            }
            catch
            {
                // Gặp lỗi khi truy cập DB, trả về dữ liệu rỗng
                return new WeatherData { Temperature = double.NaN, UpdateTime = DateTime.MinValue };
            }
        }
    }
}
