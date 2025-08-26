using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XiaoQiaoWealthJourney.Models
{
    public enum ObstacleType
    {
        Thief,
        Trap
    }

    public class Obstacle : GameObject
    {
        public ObstacleType Type { get; private set; }
        private double fallSpeed;

        public Obstacle(double x, double y, ObstacleType type)
        {
            X = x;
            Y = y;
            Width = 40;
            Height = 40;
            Type = type;
            
            switch (Type)
            {
                case ObstacleType.Thief:
                    // 小偷：碰到会被偷走50个子
                    LoadObstacleImage("thief.png", "custom_thief.png");
                    fallSpeed = 140;
                    break;
                case ObstacleType.Trap:
                    // 陷阱：踩中后5秒内无法收集钱币
                    LoadObstacleImage("trap.png", "custom_trap.png");
                    fallSpeed = 120;
                    break;
            }
        }
        
        private void LoadObstacleImage(string defaultImageName, string customImageName)
        {
            try
            {
                // 首先尝试加载自定义图像
                string customImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", customImageName);
                if (File.Exists(customImagePath))
                {
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(customImagePath);
                    bitmapImage.EndInit();
                    Image = bitmapImage;
                }
                else
                {
                    // 如果自定义图像不存在，加载默认图像
                    Image = new BitmapImage(new Uri($"pack://application:,,,/Assets/{defaultImageName}", UriKind.Absolute));
                }
            }
            catch (Exception)
            {
                // 如果图像加载失败，创建一个占位图像
                CreatePlaceholderImage();
            }
        }
        
        private void CreatePlaceholderImage()
        {
            // 根据障碍物类型创建不同的占位图像
            DrawingVisual drawingVisual = new DrawingVisual();
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                switch (Type)
                {
                    case ObstacleType.Thief:
                        // 绘制小偷
                        drawingContext.DrawEllipse(Brushes.Purple, null, new Point(Width/2, Height/2), Width/2, Height/2);
                        FormattedText thiefText = new FormattedText(
                            "小偷",
                            System.Globalization.CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface("SimHei"),
                            12,
                            Brushes.White,
                            1.0);
                        drawingContext.DrawText(thiefText, new Point(Width/2 - thiefText.Width/2, Height/2 - thiefText.Height/2));
                        break;
                    case ObstacleType.Trap:
                        // 绘制陷阱
                        drawingContext.DrawEllipse(Brushes.Brown, null, new Point(Width/2, Height/2), Width/2, Height/2);
                        FormattedText trapText = new FormattedText(
                            "陷阱",
                            System.Globalization.CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface("SimHei"),
                            12,
                            Brushes.White,
                            1.0);
                        drawingContext.DrawText(trapText, new Point(Width/2 - trapText.Width/2, Height/2 - trapText.Height/2));
                        break;
                }
            }
            
            RenderTargetBitmap renderBitmap = new RenderTargetBitmap(
                (int)Width, (int)Height, 96, 96, PixelFormats.Pbgra32);
            renderBitmap.Render(drawingVisual);
            Image = renderBitmap;
        }

        public override void Update(double deltaTime)
        {
            Y += fallSpeed * deltaTime;
        }

        public override void Render(DrawingContext drawingContext)
        {
            drawingContext.DrawImage(Image, new Rect(X, Y, Width, Height));
        }
    }
}