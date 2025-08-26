using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XiaoQiaoWealthJourney.Models
{
public enum CoinType
{
    Coin5,
    Coin10,
    Coin20,
    Coin50,
    Coin100,
    RedPacket,
    FakeCoin
}

    public class Coin : GameObject
    {
        public CoinType Type { get; private set; }
        public int Value { get; private set; }
        private double fallSpeed;
        private Random random = new Random();

        public Coin(double x, double y, CoinType type)
        {
            X = x;
            Y = y;
            Width = 30;
            Height = 30;
            Type = type;
            
            switch (Type)
            {
                case CoinType.Coin5:
                    Value = 5;
                    LoadCoinImage("coin5.png", "custom_coin5.png");
                    fallSpeed = 100;
                    break;
                case CoinType.Coin10:
                    Value = 10;
                    LoadCoinImage("coin10.png", "custom_coin10.png");
                    fallSpeed = 120;
                    break;
                case CoinType.Coin20:
                    Value = 20;
                    LoadCoinImage("coin20.png", "custom_coin20.png");
                    fallSpeed = 150;
                    break;
                case CoinType.Coin50:
                    Value = 50;
                    LoadCoinImage("coin50.png", "custom_coin50.png");
                    fallSpeed = 160;
                    break;
                case CoinType.Coin100:
                    Value = 100;
                    LoadCoinImage("coin100.png", "custom_coin100.png");
                    fallSpeed = 170;
                    break;
                case CoinType.RedPacket:
                    Value = random.Next(50, 101); // 50-100随机值
                    LoadCoinImage("redpacket.png", "custom_redpacket.png");
                    fallSpeed = 180;
                    break;
                case CoinType.FakeCoin:
                    Value = -20;
                    LoadCoinImage("fakecoin.png", "custom_fakecoin.png");
                    fallSpeed = 130;
                    break;
            }
        }
        
        private void LoadCoinImage(string defaultImageName, string customImageName)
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
            // 根据钱币类型创建不同颜色的占位图像
            Color color;
            switch (Type)
            {
                case CoinType.Coin5:
                    color = Colors.Yellow;
                    break;
                case CoinType.Coin10:
                    color = Colors.Gold;
                    break;
                case CoinType.Coin20:
                    color = Colors.Orange;
                    break;
                case CoinType.RedPacket:
                    color = Colors.Red;
                    break;
                case CoinType.FakeCoin:
                    color = Colors.Gray;
                    break;
                default:
                    color = Colors.White;
                    break;
            }
            
            DrawingVisual drawingVisual = new DrawingVisual();
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                drawingContext.DrawEllipse(new SolidColorBrush(color), null, new Point(Width/2, Height/2), Width/2, Height/2);
                
                // 在钱币上绘制面额
                FormattedText text = new FormattedText(
                    Value.ToString(),
                    System.Globalization.CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Arial"),
                    12,
                    Brushes.Black,
                    1.0);
                
                drawingContext.DrawText(text, new Point(Width/2 - text.Width/2, Height/2 - text.Height/2));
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