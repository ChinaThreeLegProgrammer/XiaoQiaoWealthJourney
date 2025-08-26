using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XiaoQiaoWealthJourney.Models
{
    public abstract class GameObject
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public ImageSource Image { get; set; }
        public bool IsActive { get; set; } = true;

        public Rect Bounds => new Rect(X, Y, Width, Height);

        public bool Intersects(GameObject other)
        {
            return Bounds.IntersectsWith(other.Bounds);
        }

        public abstract void Update(double deltaTime);
        public abstract void Render(DrawingContext drawingContext);
    }
}