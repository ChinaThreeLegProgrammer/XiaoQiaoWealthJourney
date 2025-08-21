using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;

namespace XiaoQiaoWealthJourney.Models
{
    public class Player : GameObject
    {
        public int Lives { get; set; } = 3;
        public int Score { get; set; } = 0;
        public bool IsInvincible { get; set; } = false;
        public bool HasGoldIngot { get; set; } = false;
        public bool IsTrapped { get; set; } = false;
        public double TrapTimer { get; set; } = 0;
        public int ConsecutiveCoins { get; set; } = 0;
        public int LastCoinValue { get; set; } = 0;

        private double speed = 200;
        private bool useGif = false;
        private ImageSource[] animationFrames;
        private int currentFrameIndex = 0;
        private double frameTimer = 0;
        private double frameDuration = 0.1; // 每帧持续0.1秒

        public Player(double x, double y)
        {
            X = x;
            Y = y;
            Width = 50;
            Height = 50;
            
            // 默认使用静态图像
            LoadDefaultImage();
            
            // 尝试加载自定义图像
            TryLoadCustomImage();
        }

        public void Move(double dx, double dy, double gameWidth, double gameHeight, double deltaTime)
        {
            X += dx * speed * deltaTime;
            Y += dy * speed * deltaTime;

            // 确保玩家不会移出游戏区域
            X = Math.Max(0, Math.Min(X, gameWidth - Width));
            Y = Math.Max(0, Math.Min(Y, gameHeight - Height));
        }
        
        private void LoadDefaultImage()
        {
            // 加载默认图像
            try
            {
                Image = new BitmapImage(new Uri("pack://application:,,,/Assets/player.png", UriKind.Absolute));
            }
            catch (Exception)
            {
                // 如果默认图像加载失败，创建一个蓝色方块作为玩家图像
                DrawingVisual drawingVisual = new DrawingVisual();
                using (DrawingContext drawingContext = drawingVisual.RenderOpen())
                {
                    drawingContext.DrawRectangle(Brushes.Blue, null, new Rect(0, 0, Width, Height));
                }
                
                RenderTargetBitmap renderBitmap = new RenderTargetBitmap(
                    (int)Width, (int)Height, 96, 96, PixelFormats.Pbgra32);
                renderBitmap.Render(drawingVisual);
                Image = renderBitmap;
            }
        }
        
        private void TryLoadCustomImage()
        {
            // 尝试从Assets文件夹加载自定义图像
            string customImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "custom_player.gif");
            string customStaticImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "custom_player.png");
            
            try
            {
                if (File.Exists(customImagePath))
                {
                    // 加载GIF动画
                    LoadGifAnimation(customImagePath);
                    useGif = true;
                }
                else if (File.Exists(customStaticImagePath))
                {
                    // 加载静态图像
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(customStaticImagePath);
                    bitmapImage.EndInit();
                    Image = bitmapImage;
                }
            }
            catch (Exception)
            {
                // 如果自定义图像加载失败，继续使用默认图像
            }
        }
        
        private void LoadGifAnimation(string gifPath)
        {
            try
            {
                GifBitmapDecoder decoder = new GifBitmapDecoder(
                    new Uri(gifPath, UriKind.Absolute),
                    BitmapCreateOptions.PreservePixelFormat,
                    BitmapCacheOption.Default);
                
                animationFrames = new ImageSource[decoder.Frames.Count];
                for (int i = 0; i < decoder.Frames.Count; i++)
                {
                    animationFrames[i] = decoder.Frames[i];
                }
                
                if (animationFrames.Length > 0)
                {
                    Image = animationFrames[0];
                }
            }
            catch (Exception)
            {
                // 如果GIF加载失败，回退到默认图像
                useGif = false;
            }
        }

        public override void Update(double deltaTime)
        {
            if (IsTrapped)
            {
                TrapTimer -= deltaTime;
                if (TrapTimer <= 0)
                {
                    IsTrapped = false;
                    TrapTimer = 0;
                }
            }
            
            // 更新GIF动画
            if (useGif && animationFrames != null && animationFrames.Length > 1)
            {
                frameTimer += deltaTime;
                if (frameTimer >= frameDuration)
                {
                    frameTimer = 0;
                    currentFrameIndex = (currentFrameIndex + 1) % animationFrames.Length;
                    Image = animationFrames[currentFrameIndex];
                }
            }
        }

        public override void Render(DrawingContext drawingContext)
        {
            drawingContext.DrawImage(Image, new Rect(X, Y, Width, Height));
            
            // 如果玩家被困住，绘制一个指示器
            if (IsTrapped)
            {
                drawingContext.DrawEllipse(
                    null,
                    new Pen(Brushes.Red, 2),
                    new Point(X + Width / 2, Y + Height / 2),
                    Width / 2 + 5,
                    Height / 2 + 5);
            }
            
            // 如果玩家有金元宝，绘制一个指示器
            if (HasGoldIngot)
            {
                drawingContext.DrawEllipse(
                    Brushes.Gold,
                    null,
                    new Point(X + Width - 10, Y + 10),
                    8,
                    8);
            }
        }
    }
}