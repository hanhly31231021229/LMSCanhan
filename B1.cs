using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LMSCanhan
{
    public partial class B1 : Form
    {
        private double targetOpacity = 1.0;
        private double startOpacity = 0.0;
        private double opacityStep = 0.05;

        public B1()
        {
            InitializeComponent();
            this.Opacity = 1.0; // 
        }
        private void B1_Load(object sender, EventArgs e)
        {
            // Default selection
            cmbCity.SelectedIndex = 0;
            // Pre-fill coordinates for known cities (optional)
            SetCoordinatesForCity(cmbCity.SelectedItem?.ToString() ?? "");


            //PrintResourceNames();
        }

        private void PrintResourceNames()
        {
            var rm = Properties.Resources.ResourceManager;
            var rs = rm.GetResourceSet(CultureInfo.CurrentUICulture, true, true);
            foreach (DictionaryEntry entry in rs)
            {
                System.Diagnostics.Debug.WriteLine("Resource name: " + entry.Key.ToString());
            }
        }

        private void cmbCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cmbCity.SelectedItem?.ToString() ?? "";
            bool isOther = selected == "Khác";
            txtLat.Enabled = isOther;
            txtLon.Enabled = isOther;

            SetCoordinatesForCity(selected);
        }

        private void SetCoordinatesForCity(string city)
        {
            switch (city)
            {
                case "TP. Hồ Chí Minh":
                    txtLat.Text = "10.776"; // vĩ độ
                    txtLon.Text = "106.700"; // kinh độ
                    break;
                case "Hà Nội":
                    txtLat.Text = "21.028";
                    txtLon.Text = "105.834";
                    break;
                case "Đà Nẵng":
                    txtLat.Text = "16.047";
                    txtLon.Text = "108.206";
                    break;
                case "Khác":
                    txtLat.Text = "";
                    txtLon.Text = "";
                    break;
                default:
                    txtLat.Text = "";
                    txtLon.Text = "";
                    break;
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            // Read coordinates
            string lat = txtLat.Text.Trim();
            string lon = txtLon.Text.Trim();

            if (string.IsNullOrWhiteSpace(lat) || string.IsNullOrWhiteSpace(lon))
            {
                MessageBox.Show("Vui lòng nhập Vĩ độ và Kinh độ (hoặc chọn tỉnh).", "Thiếu tọa độ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate numeric
            if (!double.TryParse(lat.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double latitude) ||
                !double.TryParse(lon.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double longitude))
            {
                MessageBox.Show("Vĩ độ/Kinh độ không đúng định dạng số.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Build URL
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude.ToString(CultureInfo.InvariantCulture)}&longitude={longitude.ToString(CultureInfo.InvariantCulture)}&current_weather=true";

            try
            {
                btnUpdate.Enabled = false;
                btnUpdate.Text = "Đang tải...";

                using (HttpClient client = new HttpClient())
                {
                    var res = await client.GetAsync(url);
                    res.EnsureSuccessStatusCode();
                    string result = await res.Content.ReadAsStringAsync();

                    dynamic data = JsonConvert.DeserializeObject(result);

                    // extract values safely
                    double temp = Convert.ToDouble(data?.current_weather?.temperature ?? double.NaN);
                    double wind = Convert.ToDouble(data?.current_weather?.windspeed ?? double.NaN);
                    string time = Convert.ToString(data?.current_weather?.time ?? DateTime.Now.ToString("s"));

                    // update labels text
                    lblTemp.Text = $"Nhiệt độ: {temp:0.0} °C";
                    lblWind.Text = $"Gió: {wind:0.0} km/h";
                    lblTime.Text = $"Cập nhật lúc: {time}";

                    // set color for temp
                    lblTemp.ForeColor = temp > 35.0 ? Color.Red : Color.FromArgb(30, 30, 30);

                    // choose icon key (resource name or file name without extension)
                    string resourceKey;

                    if (temp > 35.0)
                        resourceKey = "sun_icon";
                    else if (wind > 30.0)
                        resourceKey = "wind_icon";
                    else
                        resourceKey = "cloud_icon";

                    // get image (resource fallback)
                    Image img = GetImageFromResources(resourceKey);
                    if (img == null)
                    {
                        string exePath = Application.StartupPath;
                        string iconFile = System.IO.Path.Combine(exePath, "icons", resourceKey + ".png");
                        if (System.IO.File.Exists(iconFile))
                        {
                            try { img = Image.FromFile(iconFile); }
                            catch { img = null; }
                        }
                    }

                    picWeather.Image = img;
                    if (temp > 35)
                    {
                        picWeather.Image = Properties.Resources.sun; // thêm icon vào Resources
                    }
                    else if (wind > 30)
                    {
                        picWeather.Image = Properties.Resources.wind;
                    }
                    else
                    {
                        picWeather.Image = Properties.Resources.cloud;
                    }

                    await RunFadeInAsync();
                } // using HttpClient
            }
            catch (HttpRequestException httpEx)
            {
                MessageBox.Show("Lỗi kết nối tới API: " + httpEx.Message, "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdate.Enabled = true;
                btnUpdate.Text = "🔄 Cập nhật lại dữ liệu";
            }
        }

        /// <summary>
        /// Try to load an Image by resource name from Properties.Resources.
        /// Returns null if not found.
        /// </summary>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        private Image GetImageFromResources(string resourceName)
        {
            try
            {
                object obj = Properties.Resources.ResourceManager.GetObject(resourceName);
                if (obj is Image img) return img;
            }
            catch
            {
                // ignore
            }
            return null;
        }

        /// <summary>

        /// </summary>
        private async Task RunFadeInAsync()
        {
            // simple pop-in animation for picWeather (scale from 60% to 100%)
            var origSize = picWeather.Size;
            var origLocation = picWeather.Location;

            int steps = 8;
            double startScale = 0.6;
            double endScale = 1.0;

            for (int i = 0; i <= steps; i++)
            {
                double t = (double)i / steps;
                double scale = startScale + (endScale - startScale) * t;
                picWeather.Size = new Size((int)(origSize.Width * scale), (int)(origSize.Height * scale));
                // center it horizontally same place
                picWeather.Location = new Point(origLocation.X + (origSize.Width - picWeather.Width) / 2, origLocation.Y + (origSize.Height - picWeather.Height) / 2);
                await Task.Delay(20);
                Application.DoEvents();
            }

            // restore exactly
            picWeather.Size = origSize;
            picWeather.Location = origLocation;

            Color startColor = Color.FromArgb(180, 180, 180); // lighter
            Color endColorTemp = lblTemp.ForeColor; // already set to red or dark
            Color endColorInfo = Color.FromArgb(70, 70, 70);

            // temp label
            for (int i = 0; i <= steps; i++)
            {
                double t = (double)i / steps;
                lblTemp.ForeColor = InterpolateColor(startColor, endColorTemp, t);
                lblWind.ForeColor = InterpolateColor(startColor, endColorInfo, t);
                lblTime.ForeColor = InterpolateColor(startColor, endColorInfo, t);
                await Task.Delay(20);
                Application.DoEvents();
            }

            // ensure final colors
            lblTemp.ForeColor = endColorTemp;
            lblWind.ForeColor = endColorInfo;
            lblTime.ForeColor = endColorInfo;
        }

        private Color InterpolateColor(Color a, Color b, double t)
        {
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            int r = (int)(a.R + (b.R - a.R) * t);
            int g = (int)(a.G + (b.G - a.G) * t);
            int bl = (int)(a.B + (b.B - a.B) * t);
            return Color.FromArgb(r, g, bl);
        }

        private void fadeTimer_Tick(object sender, EventArgs e)
        {
            // left for extensibility
        }
    }
}
