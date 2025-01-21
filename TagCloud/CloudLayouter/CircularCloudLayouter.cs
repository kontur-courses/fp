using System.Drawing;
using TagCloud.Config;
using TagCloud.Models;

namespace TagCloud.CloudLayouter
{
    public class CircularCloudLayouter : ICloudLayouter
    {
        private AppConfig appConfig;

        public CircularCloudLayouter(AppConfig appConfig)
        {
            this.appConfig = appConfig;
        }

        public Result<RectangleF> GetPossibleNextRectangle(IEnumerable<RectangleF> cloudRectangles, SizeF rectangleSize)
        {
            if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
                return Result.Fail<RectangleF>("the width and height of the rectangle must be positive numbers");

            return Result.Of(() =>FindPossibleNextRectangle(cloudRectangles, rectangleSize));
        }

        private RectangleF FindPossibleNextRectangle(IEnumerable<RectangleF> cloudRectangles, SizeF rectangleSize)
        {
            var cloudLayouterConfig = appConfig.CloudLayouterConfig;
            var imageConfig = appConfig.ImageConfig;

            var center = new Point(imageConfig.Width / 2, imageConfig.Height / 2);

            var radius = cloudLayouterConfig.Radius;
            var angle = cloudLayouterConfig.Angle;

            while (true)
            {
                var point = new Point(
                    (int)(center.X + radius * Math.Cos(angle)),
                    (int)(center.Y + radius * Math.Sin(angle))
                );

                var possibleRectangle = new RectangleF(point, rectangleSize);

                if (!cloudRectangles.Any(rectangle => rectangle.IntersectsWith(possibleRectangle)))
                    return possibleRectangle;

                angle += cloudLayouterConfig.DeltaAngle;
                radius += cloudLayouterConfig.DeltaRadius;
            }
        }
    }
}
