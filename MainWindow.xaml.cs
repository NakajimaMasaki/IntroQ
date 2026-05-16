using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace IntroQuiz
{
    public partial class MainWindow : Window
    {
        string Kakegoe = ".\\Data\\掛け声.m4a";

        //========================================
        // 曲情報
        //========================================
        class SongInfo
        {
            public string Mp3Path { get; set; }
            // 先頭無音スキップ(ms)
            public int SkipMs { get; set; }
        }

        //========================================
        // フィールド
        //========================================
        SongInfo songInfo;
        bool isPlaying = false;

        //========================================
        // コンストラクタ
        //========================================
        public MainWindow()
        {
            InitializeComponent();

            ShoutPlayer.Stop();
            ShoutPlayer.Source = new Uri(System.IO.Path.GetFullPath(Kakegoe));
            ShoutPlayer.Play();    //プリロード
            ShoutPlayer.Pause();   //プリロード
        }

        //========================================
        // TXT読込
        //========================================
        private async void BtnLoad_Click(object sender,RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Multiselect = false;
            dlg.Filter = "TXT Files|*.txt";

            if (dlg.ShowDialog() != true)
                return;

            songInfo = null;
            var txtFile = dlg.FileName;
            try
            {
                string[] lines = File.ReadAllLines(txtFile);
                SongInfo info = new SongInfo();
                info.Mp3Path = lines[0].Trim();
                info.SkipMs = int.Parse(lines[1].Trim());
                if (File.Exists(info.Mp3Path))
                {
                    songInfo = info;
                }
            }
            catch
            {
                // 読み込み失敗無視
            }

            if (songInfo == null)
            {
                MessageBox.Show("有効なTXTがありません");

                return;
            }

            await LoadSong();
        }

        //========================================
        // 曲ロード
        //========================================
        async Task LoadSong()
        {
            if (songInfo == null)
                return;

            TxtSong.Text = Path.GetFileName(songInfo.Mp3Path);
            IntroPlayer.Stop();
            IntroPlayer.Source = new Uri(System.IO.Path.GetFullPath(songInfo.Mp3Path));

            //プリロード
            var v = IntroPlayer.Volume;
            IntroPlayer.Volume = 0;
            IntroPlayer.Play();    
            await Task.Delay(3*1000);
            IntroPlayer.Stop();
            IntroPlayer.Volume = v;
            IntroPlayer.Position = new TimeSpan(0,0,0);
        }

        //========================================
        // 再生
        //========================================
        async Task PlayIntro(double seconds)
        {
            if (songInfo == null || isPlaying)
                return;

            SetButtons(false);

            try
            {
                //****************************
                // 掛け声
                //****************************
                ShoutPlayer.Stop();
                ShoutPlayer.Play();
                while (true)
                {
                    await Task.Delay(10);
                    double pos = ShoutPlayer.Position.TotalMilliseconds;
                    if (pos > ShoutPlayer.NaturalDuration.TimeSpan.TotalMilliseconds - 10)
                    {
                        break;
                    }
                }
                ShoutPlayer.Stop();

                System.Threading.Thread.Sleep(15 * 100);

                //****************************
                // イントロ再生
                //****************************
                IntroPlayer.Stop();
                IntroPlayer.Position = TimeSpan.FromMilliseconds(songInfo.SkipMs);
                IntroPlayer.Play();
                // 停止位置(ms)
                double stopMs = songInfo.SkipMs + (seconds * 1000);
                // 監視
                while (true)
                {
                    await Task.Delay(10);
                    double pos = IntroPlayer.Position.TotalMilliseconds;
                    if (pos >= stopMs)
                    {
                        break;
                    }
                }
                IntroPlayer.Stop();
            }
            finally
            {
                SetButtons(true);
            }
        }

        //========================================
        // ボタン制御
        //========================================
        void SetButtons(bool enable)
        {
            BtnLoad.IsEnabled = enable;
            Btn1.IsEnabled = enable;
            Btn1_5.IsEnabled = enable;
            Btn2.IsEnabled = enable;
            Btn3.IsEnabled = enable;
            Btn4.IsEnabled = enable;
            Btn5.IsEnabled = enable;
            Btn30.IsEnabled = enable;
            isPlaying = !enable;
        }

        //========================================
        // 秒ボタン
        //========================================
        private async void Btn1_Click(object sender,RoutedEventArgs e)
        {
            await PlayIntro(1);
        }

        private async void Btn1_5_Click(object sender,RoutedEventArgs e)
        {
            await PlayIntro(1.5);
        }

        private async void Btn2_Click(object sender, RoutedEventArgs e)
        {
            await PlayIntro(2);
        }

        private async void Btn3_Click(object sender,RoutedEventArgs e)
        {
            await PlayIntro(3);
        }

        private async void Btn4_Click(object sender, RoutedEventArgs e)
        {
            await PlayIntro(4);
        }

        private async void Btn5_Click(object sender,RoutedEventArgs e)
        {
            await PlayIntro(5);
        }

        private async void Btn30_Click(object sender,RoutedEventArgs e)
        {
            await PlayIntro(30);
        }
        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            IntroPlayer.Pause();
        }
        private void BtnResume_Click(object sender, RoutedEventArgs e)
        {
            IntroPlayer.Play();
        }
        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            IntroPlayer.Stop();
            SetButtons(true);
        }
    }
}