using System;
using System.Text;
using boundingBoxTuple = (double minX, double minY, double maxX, double maxY);


namespace Lab2
{
    public readonly struct Point
    {
        public readonly double X;
        public readonly double Y;

        public Point(double x, double y) {
            X = x;
            Y = y;
        }

        public double Distance(Point other) {
            double x = (this.X - other.X) * (this.X - other.X);
            double y = (this.Y - other.Y) * (this.Y - other.Y);
            double result = Math.Sqrt(x + y);
            return result;
        }

        public override string ToString()
        {
            string res = $"({this.X}, {this.Y})";
            return res;
        }
    }

    public static class Utils{
        public static bool AreRelativelyEqual(double d1, double d2, double tolerance = 1e-6) {
            if (d1 == d2) {
                return true;
            }

            double diff = Math.Abs(d1 - d2);
            double largest = double.MaxMagnitude(d1, d2);

            if (largest == 0 || diff < tolerance)
            {
                return true;
                
            }
            double res = diff / largest;

            if (res <= tolerance) {
                return true;
            }

            return false;
        }

        public static boundingBoxTuple GetBoundingBox(List<Point> points) {
            double minX = points.Last().X;
            double minY = points.Last().X;
            double maxX = points.Last().X;
            double maxY = points.Last().X;

            foreach (Point p in points) {
                if (p.X < minX)
                {
                    minX = p.X;
                }
                if (p.Y < minY) {
                    minY = p.Y;
                }
                if (p.X > maxX) { 
                    maxX = p.X;
                }
                if (p.Y > maxY) { 
                    maxY = p.Y;
                }
            }
            boundingBoxTuple b = new boundingBoxTuple(minX, minY, maxX, maxY);
            return b;
        }
    }
}
