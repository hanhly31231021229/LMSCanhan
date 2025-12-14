using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
namespace LMSCanhan
{
    public partial class MainForm : Form
    {
        // ======= CONFIG =======
        private const string API_KEY = "AIzaSyCSinkMad8aST9rzQhKwJEEEYiuQXxELgc";
        private const string REGION_CODE = "VN";
        private const int MAX_RESULTS = 25;
        private const string sqliteConnString = "Data Source=youtube_trending.db;Version=3;";
        // =======================

        private HttpClient httpClient = new HttpClient();
        private List<YTVideo> videos = new List<YTVideo>();

        public MainForm()
        {
            InitializeComponent();
            InitializeDataGridColumns();
            this.Load += Form1_Load;

            // tạo CSDL nếu chưa có
            using var conn = new SQLiteConnection(sqliteConnString);
            conn.Open();
            string createTable = @"
                CREATE TABLE IF NOT EXISTS Trending (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VideoId TEXT,
                    Title TEXT,
                    ChannelTitle TEXT,
                    ViewCount INTEGER,
                    LikeCount INTEGER,
                    Description TEXT,
                    PublishedAt TEXT,
                    SavedDate TEXT
                );";
            using var cmd = new SQLiteCommand(createTable, conn);
            cmd.ExecuteNonQuery();
        }

        private void InitializeDataGridColumns()
        {
            dgvVideos.Columns.Clear();
            dgvVideos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Title" });
            dgvVideos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Channel", HeaderText = "Channel" });
            dgvVideos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Views", HeaderText = "Views", FillWeight = 20 });
            dgvVideos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Likes", HeaderText = "Likes", FillWeight = 20 });
            dgvVideos.Columns.Add(new DataGridViewTextBoxColumn { Name = "PublishedAt", HeaderText = "Published", FillWeight = 30 });
            dgvVideos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Description" });
            dgvVideos.Columns.Add(new DataGridViewTextBoxColumn { Name = "VideoId", HeaderText = "VideoId", Visible = false });
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Initializing WebView...";
            try
            {
                await webView.EnsureCoreWebView2Async();
                lblStatus.Text = "Ready";
            }
            catch
            {
                lblStatus.Text = "WebView2 not available - will open browser on Play";
            }

            await LoadTrendingAsync();
            btnTrending.BringToFront();
            btnSearch.BringToFront();
            btnPlay.BringToFront();
            btnTrending.Enabled = true;
            btnSearch.Enabled = true;
            btnPlay.Enabled = true;
        }

        private class YTVideo
        {
            public string VideoId { get; set; }
            public string Title { get; set; }
            public string ChannelTitle { get; set; }
            public long ViewCount { get; set; }
            public long LikeCount { get; set; }
            public string Description { get; set; }
            public string PublishedAt { get; set; }
            public string ThumbnailUrl { get; set; }
        }

        private void SetUiBusy(string text)
        {
            if (btnTrending != null) btnTrending.Enabled = false;
            if (btnSearch != null) btnSearch.Enabled = false;
            if (btnPlay != null) btnPlay.Enabled = false;
        }

        private void SetUiReady(string text)
        {
            if (btnTrending != null) btnTrending.Enabled = false;
            if (btnSearch != null) btnSearch.Enabled = false;
            if (btnPlay != null) btnPlay.Enabled = false;
        }

        private async Task LoadTrendingAsync()
        {
            try
            {
                SetUiBusy("Loading trending...");

                string today = DateTime.Today.ToString("yyyy-MM-dd");
                List<YTVideo> trendingFromDb = new List<YTVideo>();

                // check CSDL có trending hôm nay chưa
                using (var conn = new SQLiteConnection(sqliteConnString))
                {
                    conn.Open();
                    using var cmdCheck = new SQLiteCommand("SELECT * FROM Trending WHERE SavedDate=@date", conn);
                    cmdCheck.Parameters.AddWithValue("@date", today);
                    using var reader = cmdCheck.ExecuteReader();
                    while (reader.Read())
                    {
                        trendingFromDb.Add(new YTVideo
                        {
                            VideoId = reader["VideoId"].ToString(),
                            Title = reader["Title"].ToString(),
                            ChannelTitle = reader["ChannelTitle"].ToString(),
                            ViewCount = Convert.ToInt64(reader["ViewCount"]),
                            LikeCount = Convert.ToInt64(reader["LikeCount"]),
                            Description = reader["Description"].ToString(),
                            PublishedAt = reader["PublishedAt"].ToString()
                        });
                    }
                }

                dgvVideos.Rows.Clear();
                videos.Clear();

                if (trendingFromDb.Count > 0)
                {
                    // load từ DB
                    videos = trendingFromDb;
                    foreach (var v in videos)
                    {
                        dgvVideos.Rows.Add(v.Title, v.ChannelTitle, v.ViewCount.ToString("N0"), v.LikeCount.ToString("N0"), v.PublishedAt, v.Description, v.VideoId);
                    }
                    SetUiReady($"Loaded trending from DB: {videos.Count}");
                    return;
                }

                // load từ Youtube API
                string url = $"https://www.googleapis.com/youtube/v3/videos?part=snippet,statistics&chart=mostPopular&regionCode={REGION_CODE}&maxResults={MAX_RESULTS}&key={API_KEY}";
                var resp = await httpClient.GetAsync(url);
                if (!resp.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Error fetching trending: {resp.StatusCode}\n{await resp.Content.ReadAsStringAsync()}");
                    SetUiReady("Error loading trending");
                    return;
                }

                string json = await resp.Content.ReadAsStringAsync();
                var j = JObject.Parse(json);
                var items = (JArray)j["items"];

                using var connInsert = new SQLiteConnection(sqliteConnString);
                connInsert.Open();

                foreach (var it in items)
                {
                    var snippet = it["snippet"];
                    var stats = it["statistics"];
                    var vid = new YTVideo
                    {
                        VideoId = (string)it["id"],
                        Title = (string)snippet["title"] ?? "",
                        ChannelTitle = (string)snippet["channelTitle"] ?? "",
                        ViewCount = stats != null && stats["viewCount"] != null ? (long)(stats.Value<long?>("viewCount") ?? 0) : 0,
                        LikeCount = stats != null && stats["likeCount"] != null ? (long)(stats.Value<long?>("likeCount") ?? 0) : 0,
                        Description = (string)snippet["description"] ?? "",
                        PublishedAt = (string)snippet["publishedAt"] ?? "",
                        ThumbnailUrl = (string)snippet["thumbnails"]?["medium"]?["url"] ?? (string)snippet["thumbnails"]?["default"]?["url"]
                    };
                    videos.Add(vid);

                    // lưu vào CSDL
                    using var cmdInsert = new SQLiteCommand(@"
                        INSERT INTO Trending (VideoId, Title, ChannelTitle, ViewCount, LikeCount, Description, PublishedAt, SavedDate)
                        VALUES (@vid, @title, @channel, @views, @likes, @desc, @pub, @date)", connInsert);
                    cmdInsert.Parameters.AddWithValue("@vid", vid.VideoId);
                    cmdInsert.Parameters.AddWithValue("@title", vid.Title);
                    cmdInsert.Parameters.AddWithValue("@channel", vid.ChannelTitle);
                    cmdInsert.Parameters.AddWithValue("@views", vid.ViewCount);
                    cmdInsert.Parameters.AddWithValue("@likes", vid.LikeCount);
                    cmdInsert.Parameters.AddWithValue("@desc", vid.Description);
                    cmdInsert.Parameters.AddWithValue("@pub", vid.PublishedAt);
                    cmdInsert.Parameters.AddWithValue("@date", today);
                    cmdInsert.ExecuteNonQuery();

                    dgvVideos.Rows.Add(vid.Title, vid.ChannelTitle, vid.ViewCount.ToString("N0"), vid.LikeCount.ToString("N0"), vid.PublishedAt, vid.Description, vid.VideoId);
                }

                SetUiReady($"Loaded trending from YouTube: {videos.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                SetUiReady("Error");
            }
        }

        private async Task SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) { MessageBox.Show("Please enter search terms."); return; }

            try
            {
                SetUiBusy($"Searching \"{query}\"...");
                videos.Clear();
                dgvVideos.Rows.Clear();

                string urlSearch = $"https://www.googleapis.com/youtube/v3/search?part=snippet&type=video&maxResults={MAX_RESULTS}&q={Uri.EscapeDataString(query)}&regionCode={REGION_CODE}&key={API_KEY}";
                var resp = await httpClient.GetAsync(urlSearch);
                if (!resp.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Search error: {resp.StatusCode}\n{await resp.Content.ReadAsStringAsync()}");
                    SetUiReady("Search error");
                    return;
                }

                string jsonSearch = await resp.Content.ReadAsStringAsync();
                var jSearch = JObject.Parse(jsonSearch);
                var items = (JArray)jSearch["items"];
                var ids = items.Select(it => (string)it["id"]?["videoId"]).Where(id => !string.IsNullOrEmpty(id)).ToList();
                if (ids.Count == 0) { SetUiReady("No results"); return; }

                string idsParam = string.Join(",", ids);
                string urlVideos = $"https://www.googleapis.com/youtube/v3/videos?part=snippet,statistics&id={idsParam}&key={API_KEY}";
                var resp2 = await httpClient.GetAsync(urlVideos);
                if (!resp2.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Videos error: {resp2.StatusCode}\n{await resp2.Content.ReadAsStringAsync()}");
                    SetUiReady("Error");
                    return;
                }

                string jsonVideos = await resp2.Content.ReadAsStringAsync();
                var jVideos = JObject.Parse(jsonVideos);
                var items2 = (JArray)jVideos["items"];

                foreach (var it in items2)
                {
                    var snippet = it["snippet"];
                    var stats = it["statistics"];
                    var vid = new YTVideo
                    {
                        VideoId = (string)it["id"],
                        Title = (string)snippet["title"] ?? "",
                        ChannelTitle = (string)snippet["channelTitle"] ?? "",
                        ViewCount = stats != null && stats["viewCount"] != null ? (long)(stats.Value<long?>("viewCount") ?? 0) : 0,
                        LikeCount = stats != null && stats["likeCount"] != null ? (long)(stats.Value<long?>("likeCount") ?? 0) : 0,
                        Description = (string)snippet["description"] ?? "",
                        PublishedAt = (string)snippet["publishedAt"] ?? "",
                        ThumbnailUrl = (string)snippet["thumbnails"]?["medium"]?["url"] ?? (string)snippet["thumbnails"]?["default"]?["url"]
                    };
                    videos.Add(vid);
                    dgvVideos.Rows.Add(vid.Title, vid.ChannelTitle, vid.ViewCount.ToString("N0"), vid.LikeCount.ToString("N0"), vid.PublishedAt, vid.Description, vid.VideoId);
                }

                SetUiReady($"Search results: {videos.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                SetUiReady("Error");
            }
        }


        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            await SearchAsync(txtSearch.Text.Trim());
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            PlaySelected();
        }

        private void DgvVideos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) PlaySelected();
        }

        private async void BtnTrending_Click(object sender, EventArgs e)
        {
            await LoadTrendingAsync();
        }

        private void PlaySelected()
        {
            if (dgvVideos.SelectedRows.Count == 0) { MessageBox.Show("Please select a video first."); return; }
            string id = dgvVideos.SelectedRows[0].Cells["VideoId"].Value?.ToString();
            if (string.IsNullOrEmpty(id)) return;
            string url = $"https://www.youtube.com/watch?v={id}";

            if (webView?.CoreWebView2 != null)
            {
                webView.CoreWebView2.Navigate(url);
            }
            else
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot open browser: " + ex.Message);
                }
            }
        }

        private async void DgvVideos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVideos.SelectedRows.Count == 0) return;
            var videoId = dgvVideos.SelectedRows[0].Cells["VideoId"].Value?.ToString();
            if (string.IsNullOrEmpty(videoId)) return;

            var v = videos.FirstOrDefault(x => x.VideoId == videoId);
            if (v == null) return;

            lblStatus.Text = $"Selected: {v.Title}";

            if (!string.IsNullOrEmpty(v.ThumbnailUrl))
            {
                try
                {
                    using var s = await httpClient.GetStreamAsync(v.ThumbnailUrl);
                    picThumbnail.Image?.Dispose();
                    picThumbnail.Image = Image.FromStream(s);
                }
                catch
                {
                    picThumbnail.Image = null;
                }
            }
            else picThumbnail.Image = null;
        }


    }
}
