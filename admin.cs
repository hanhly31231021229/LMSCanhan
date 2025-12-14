using Microsoft.Data.Sqlite;
using Newtonsoft.Json.Linq;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LMSCanhan
{
    public partial class Admin : Form
    {
        private const string DB_FILE = "weather_alert.db";
        private const string HANOI_LAT = "21.028";
        private const string HANOI_LON = "105.834";
        private readonly HttpClient httpClient = new HttpClient();

        // Dùng Timer của Windows Forms để tự động cập nhật
        private readonly System.Windows.Forms.Timer updateTimer = new System.Windows.Forms.Timer();

        private double lastTemp = double.NaN;
        private bool isInitialUpdate = true; // Dùng để xác định lần cập nhật đầu tiên

        public Admin()
        {
            InitializeComponent();
            EnsureWeatherDatabase();
            this.Text = "App 1 (Admin) - Cập nhật Hà Nội";

            updateTimer.Interval = 5000; // Mỗi 5 giây cập nhật 1 lần

            // Gán hàm xử lý cho sự kiện Tick và Load
            updateTimer.Tick += UpdateTimer_Tick;
            this.Load += Admin_Load;
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            updateTimer.Start();
            _ = UpdateWeatherAndDbAsync(); // Gọi cập nhật ngay khi form mở
        }

        private async void UpdateTimer_Tick(object sender, EventArgs e)
        {
            await UpdateWeatherAndDbAsync();
        }

        private async Task UpdateWeatherAndDbAsync()
        {
            // Bước 1: Hiển thị thông báo đang tải dữ liệu
            lblStatus.Text = $"Đang lấy dữ liệu ({DateTime.Now:HH:mm:ss})...";
            this.Refresh(); // Cập nhật ngay UI để tránh bị trễ

            try
            {
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={HANOI_LAT}&longitude={HANOI_LON}&current_weather=true&timezone=Asia/Ho_Chi_Minh";
                var resp = await httpClient.GetAsync(url);
                resp.EnsureSuccessStatusCode();

                var json = await resp.Content.ReadAsStringAsync();
                var j = JObject.Parse(json);

                double currentTemp = j["current_weather"]?["temperature"]?.Value<double>() ?? double.NaN;

                if (!double.IsNaN(currentTemp))
                {
                    // ------------------------------------------------------------
                    // Bước 2: Cập nhật giao diện hiển thị
                    // Cập nhật số đo và đổi màu tương ứng theo nhiệt độ
                    lblTemp.Text = $"{currentTemp.ToString("0.0", CultureInfo.InvariantCulture)}°C";
                    lblTemp.ForeColor = GetColorByTemp(currentTemp);
                    lblStatus.Text = $"Đã cập nhật: {DateTime.Now:HH:mm:ss}";
                    lastTemp = currentTemp;

                    // Bước 3: Làm mới UI để hiển thị dữ liệu mới nhất
                    this.Refresh();

                    // Bước 4: Ghi dữ liệu vào cơ sở dữ liệu
                    SaveCurrentTemp(currentTemp);

                    // Bước 5: Gửi tín hiệu cho form User (chỉ thực hiện một lần)
                    if (isInitialUpdate)
                    {
                        Program.AdminReadySignal.Set();
                        isInitialUpdate = false;
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Lỗi API/DB: {ex.Message.Substring(0, Math.Min(ex.Message.Length, 30))}...";
                this.Refresh();
            }
        }

        // Hàm đổi màu hiển thị dựa theo mức nhiệt độ (đồng bộ với User Form)
        private Color GetColorByTemp(double temp)
        {
            if (temp >= 35) return Color.FromArgb(255, 100, 100); // Nóng – đỏ nhạt
            if (temp <= 15) return Color.FromArgb(100, 150, 255); // Lạnh – xanh nhạt
            return Color.FromArgb(150, 255, 150); // Bình thường – xanh lá nhạt
        }

        // Tạo bảng dữ liệu nếu chưa tồn tại trong SQLite
        private void EnsureWeatherDatabase()
        {
            var cs = new SqliteConnectionStringBuilder { DataSource = DB_FILE }.ToString();
            using var conn = new SqliteConnection(cs);
            conn.Open();
            string sql = @"
CREATE TABLE IF NOT EXISTS CurrentWeather (
    Id INTEGER PRIMARY KEY,
    Temperature REAL,
    UpdateTime TEXT
);";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        // Ghi hoặc cập nhật giá trị nhiệt độ hiện tại vào cơ sở dữ liệu
        private void SaveCurrentTemp(double temp)
        {
            var cs = new SqliteConnectionStringBuilder { DataSource = DB_FILE }.ToString();
            using var conn = new SqliteConnection(cs);
            conn.Open();
            // Lưu thêm thời gian cập nhật để đối chiếu ở User Form
            string updateTime = DateTime.Now.ToString("o");
            string sql = @"INSERT OR REPLACE INTO CurrentWeather (Id, Temperature, UpdateTime) VALUES (1, @temp, @time)";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@temp", temp.ToString(CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@time", updateTime);
            cmd.ExecuteNonQuery();
        }
    }
}
