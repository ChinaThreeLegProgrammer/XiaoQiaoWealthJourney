using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using XiaoQiaoWealthJourney.Models;

namespace XiaoQiaoWealthJourney.Helpers
{
    public static class ImageHelper
    {
        public static void GeneratePlaceholderImages()
        {
            string assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            Directory.CreateDirectory(assetsPath);

            // 生成玩家图像
            GenerateImage(Path.Combine(assetsPath, "player.png"), Colors.Blue, 50, 50);

            // 生成钱币图像
            GenerateImage(Path.Combine(assetsPath, "coin5.png"), Colors.Yellow, 30, 30);
            GenerateImage(Path.Combine(assetsPath, "coin10.png"), Colors.Gold, 30, 30);
            GenerateImage(Path.Combine(assetsPath, "coin20.png"), Colors.Orange, 30, 30);
            GenerateImage(Path.Combine(assetsPath, "coin50.png"), Colors.Green, 30, 30);
            GenerateImage(Path.Combine(assetsPath, "coin100.png"), Colors.Purple, 30, 30);
            GenerateImage(Path.Combine(assetsPath, "redpacket.png"), Colors.Red, 30, 30);
            GenerateImage(Path.Combine(assetsPath, "fakecoin.png"), Colors.Gray, 30, 30);

            // 生成障碍物图像
            GenerateImage(Path.Combine(assetsPath, "thief.png"), Colors.Purple, 40, 40);
            GenerateImage(Path.Combine(assetsPath, "trap.png"), Colors.Brown, 40, 40);
        }

        private static void GenerateImage(string path, Color color, int width, int height)
        {
            // 如果文件已存在，不再生成
            if (File.Exists(path))
                return;
                
            // 创建一个DrawingVisual对象
            DrawingVisual drawingVisual = new DrawingVisual();

            // 获取DrawingContext并绘制一个矩形
            using (DrawingContext drawingContext = drawingVisual.RenderOpen())
            {
                drawingContext.DrawRectangle(new SolidColorBrush(color), null, new Rect(0, 0, width, height));
            }

            // 创建RenderTargetBitmap
            RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(
                width, height, 96, 96, PixelFormats.Pbgra32);
            renderTargetBitmap.Render(drawingVisual);

            // 创建PngBitmapEncoder并保存图像
            PngBitmapEncoder pngEncoder = new PngBitmapEncoder();
            pngEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));

            using (FileStream fileStream = new FileStream(path, FileMode.Create))
            {
                pngEncoder.Save(fileStream);
            }
        }
        
        public static DrawingVisual CreateCoinImage(CoinType coinType)
        {
            DrawingVisual visual = new DrawingVisual();
            
            using (DrawingContext dc = visual.RenderOpen())
            {
                BitmapImage bitmapImage = null;
                
                switch (coinType)
                {
                    case CoinType.Coin5:
                        bitmapImage = LoadImage("Assets/coin5.png");
                        break;
                    case CoinType.Coin10:
                        bitmapImage = LoadImage("Assets/coin10.png");
                        break;
                    case CoinType.Coin20:
                        bitmapImage = LoadImage("Assets/coin20.png");
                        break;
                    case CoinType.Coin50:
                        bitmapImage = LoadImage("Assets/coin50.png");
                        break;
                    case CoinType.Coin100:
                        bitmapImage = LoadImage("Assets/coin100.png");
                        break;
                    case CoinType.RedPacket:
                        bitmapImage = LoadImage("Assets/redpacket.png");
                        break;
                    case CoinType.FakeCoin:
                        bitmapImage = LoadImage("Assets/fakecoin.png");
                        break;
                }
                
                if (bitmapImage != null)
                {
                    // 绘制图片，调整大小为合适的游戏对象尺寸
                    double width = 40;
                    double height = 25;
                    dc.DrawImage(bitmapImage, new Rect(0, 0, width, height));
                }
                else
                {
                    // 如果图片加载失败，使用备用的简单图形
                    switch (coinType)
                    {
                        case CoinType.Coin5:
                            // 5元硬币
                            dc.DrawEllipse(Brushes.Gold, new Pen(Brushes.DarkGoldenrod, 2), new Point(15, 15), 15, 15);
                            dc.DrawText(
                                new FormattedText("5", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                                    new Typeface("Arial"), 14, Brushes.Black, 1.0),
                                new Point(11, 8));
                            break;
                        case CoinType.Coin10:
                            // 10元纸币
                            dc.DrawRectangle(Brushes.LightBlue, new Pen(Brushes.Blue, 1), new Rect(0, 0, 30, 20));
                            dc.DrawText(
                                new FormattedText("10", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                                    new Typeface("Arial"), 12, Brushes.Black, 1.0),
                                new Point(8, 4));
                            break;
                        case CoinType.Coin20:
                            // 20元纸币
                            dc.DrawRectangle(Brushes.LightYellow, new Pen(Brushes.Orange, 1), new Rect(0, 0, 30, 20));
                            dc.DrawText(
                                new FormattedText("20", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                                    new Typeface("Arial"), 12, Brushes.Black, 1.0),
                                new Point(8, 4));
                            break;
                        case CoinType.Coin50:
                            // 50元纸币
                            dc.DrawRectangle(Brushes.LightGreen, new Pen(Brushes.Green, 1), new Rect(0, 0, 30, 20));
                            dc.DrawText(
                                new FormattedText("50", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                                    new Typeface("Arial"), 12, Brushes.Black, 1.0),
                                new Point(8, 4));
                            break;
                        case CoinType.Coin100:
                            // 100元纸币
                            dc.DrawRectangle(Brushes.LightPink, new Pen(Brushes.Red, 1), new Rect(0, 0, 30, 20));
                            dc.DrawText(
                                new FormattedText("100", System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                                    new Typeface("Arial"), 10, Brushes.Black, 1.0),
                                new Point(5, 4));
                            break;
                        case CoinType.RedPacket:
                            // 红包
                            dc.DrawRectangle(Brushes.Red, new Pen(Brushes.DarkRed, 1), new Rect(0, 0, 30, 25));
                            dc.DrawRectangle(Brushes.Gold, null, new Rect(10, 10, 10, 5));
                            break;
                        case CoinType.FakeCoin:
                            // 假币
                            dc.DrawEllipse(Brushes.Silver, new Pen(Brushes.Gray, 2), new Point(15, 15), 15, 15);
                            dc.DrawLine(new Pen(Brushes.Red, 2), new Point(5, 5), new Point(25, 25));
                            dc.DrawLine(new Pen(Brushes.Red, 2), new Point(25, 5), new Point(5, 25));
                            break;
                    }
                }
            }
            
            return visual;
        }
        
        public static DrawingVisual CreateObstacleImage(ObstacleType obstacleType)
        {
            DrawingVisual visual = new DrawingVisual();
            
            using (DrawingContext dc = visual.RenderOpen())
            {
                BitmapImage bitmapImage = null;
                
                switch (obstacleType)
                {
                    case ObstacleType.Thief:
                        bitmapImage = LoadImage("Assets/thief.png");
                        break;
                    case ObstacleType.Trap:
                        bitmapImage = LoadImage("Assets/trap.png");
                        break;
                }
                
                if (bitmapImage != null)
                {
                    // 绘制图片，调整大小为合适的游戏对象尺寸
                    double width = 40;
                    double height = 40;
                    dc.DrawImage(bitmapImage, new Rect(0, 0, width, height));
                }
                else
                {
                    // 如果图片加载失败，使用备用的简单图形
                    switch (obstacleType)
                    {
                        case ObstacleType.Thief:
                            // 小偷
                            dc.DrawEllipse(Brushes.Black, null, new Point(20, 15), 10, 10);
                            dc.DrawEllipse(Brushes.White, null, new Point(17, 13), 2, 2);
                            dc.DrawEllipse(Brushes.White, null, new Point(23, 13), 2, 2);
                            dc.DrawRectangle(Brushes.Black, null, new Rect(10, 25, 20, 15));
                            break;
                        case ObstacleType.Trap:
                            // 陷阱
                            dc.DrawRectangle(Brushes.Brown, null, new Rect(5, 5, 30, 30));
                            dc.DrawLine(new Pen(Brushes.Black, 2), new Point(5, 5), new Point(35, 35));
                            dc.DrawLine(new Pen(Brushes.Black, 2), new Point(35, 5), new Point(5, 35));
                            break;
                    }
                }
            }
            
            return visual;
        }
        
        public static DrawingVisual CreatePlayerImage()
        {
            DrawingVisual visual = new DrawingVisual();
            
            using (DrawingContext dc = visual.RenderOpen())
            {
                BitmapImage bitmapImage = LoadImage("Assets/player.png");
                
                if (bitmapImage != null)
                {
                    // 绘制图片，调整大小为合适的游戏对象尺寸
                    double width = 40;
                    double height = 50;
                    dc.DrawImage(bitmapImage, new Rect(0, 0, width, height));
                }
                else
                {
                    // 如果图片加载失败，使用备用的简单图形
                    // 简单的人物形象
                    dc.DrawEllipse(Brushes.LightSalmon, new Pen(Brushes.Black, 1), new Point(20, 15), 10, 10); // 头
                    dc.DrawRectangle(Brushes.Blue, new Pen(Brushes.Black, 1), new Rect(10, 25, 20, 25)); // 身体
                    dc.DrawLine(new Pen(Brushes.Black, 2), new Point(10, 30), new Point(0, 40)); // 左手
                    dc.DrawLine(new Pen(Brushes.Black, 2), new Point(30, 30), new Point(40, 40)); // 右手
                    dc.DrawLine(new Pen(Brushes.Black, 2), new Point(15, 50), new Point(10, 65)); // 左腿
                    dc.DrawLine(new Pen(Brushes.Black, 2), new Point(25, 50), new Point(30, 65)); // 右腿
                }
            }
            
            return visual;
        }
        
        private static BitmapImage LoadImage(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path, UriKind.RelativeOrAbsolute);
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.EndInit();
                    return bitmapImage;
                }
            }
            catch (Exception)
            {
                // 如果加载失败，返回null，使用备用图形
            }
            
            return null;
        }
    }
}