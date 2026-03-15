using System.Drawing.Imaging;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace LambdaStudy
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;

            // スレッド生成
            Thread thread = new Thread(CameraControl.OnFrameEvent);

            // スレッドスタート（引数にタプルでコントロールの参照を渡す）
            thread.Start((this, pictureBox1, btnStart));

            // スレッド終了待ち
            while (thread.IsAlive) await Task.Delay(100);

            btnStart.Text = "Start";
            btnStart.Enabled = true;
        }
    }

    public class CameraControl
    {
        // スレッドとして起動される関数
        public static void OnFrameEvent(object? obj)
        {
            if (obj == null) return;

            // 引数をタプルで受け取る
            var (form, pictureBox, button) = ((frmMain, PictureBox, Button))obj;
            
            // 表示色をランダムにするための変数
            Random rand = new Random();

            for (int i = 0; i < 100; i++)
            {
                // ここからラムダ式
                form.Invoke(() =>
                {
                    // ビットマップとグラフィックの作成
                    var bmp = new Bitmap(100, 100);
                    using (var grp = Graphics.FromImage(bmp))
                    {
                        // ランダム色で塗りつぶし
                        grp.Clear(Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256)));

                        // ボタンとピクチャーボックスの更新
                        button.Text = (i + 1).ToString();
                        pictureBox.Image?.Dispose();
                        pictureBox.Image = bmp;
                    }
                });

                Thread.Sleep(100);
            }
        }
    }
}
