using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class Rectangle : Shape
    {
        public double Width {
            get {
                var edges = Utils.GetBoundingBox(base._Vertices);
                double result = edges.maxX - edges.minX;
                return result;
            }
        }
        public double Height {
            get { 
                var edges = Utils.GetBoundingBox(base._Vertices);
                double result = edges.maxY - edges.minY;
                return result;
            }
        }
        public override List<Point> Vertices {
            get => base._Vertices;
            set {
                if (value.Count == 2 || value.Count == 4) {
                    var rectangle = Normalize(value);
                    base._Vertices = rectangle;
                } else
                {
                    throw new InvalidListCountException();
                }
            }
        }

        public List<Point> Normalize(List<Point> input) {
            List<Point> res = new List<Point>();
            var edges = Utils.GetBoundingBox(input);
            res.Add(new Point(edges.minX, edges.minY));
            res.Add(new Point(edges.minX, edges.maxY));
            res.Add(new Point(edges.maxX, edges.maxY));
            res.Add(new Point(edges.maxX, edges.minY));
            return res;
        }

        public Rectangle(List<Point> vertices){
            Vertices = vertices;
        }

        public Rectangle(Point p1, Point p2) { 
            List<Point> p = new List<Point>();
            p.Add(p1);
            p.Add(p2);
            Vertices = p;
        }

        public Rectangle(Point p1, Point p2, Point p3, Point p4)
        {
            List<Point> p = new List<Point>();
            p.Add(p1);
            p.Add(p2);
            p.Add(p3);
            p.Add(p4);
            Vertices = p;
        }

        public override double Area()
        {
            double res = this.Width * this.Height;
            return res;
        }

        public bool IsSquare() {
            if (this.Width == this.Height) { 
                return true;
            }
            return false;
        }

        public List<Triangle> ToTriangles() {
            List<Triangle> triangles = new List<Triangle>();
            List<Point> firstTriangle = new List<Point>() { Vertices[0], Vertices[1], Vertices[2] };
            List<Point> secondTriangle = new List<Point>() { Vertices[2], Vertices[3], Vertices[0] };
            triangles.Add(new Triangle(firstTriangle));
            triangles.Add(new Triangle(secondTriangle));
            return triangles;
        }

        public override string ToString()
        {
            string res = $"Rectangle: {base.ToString()}";
            return res;
        }
    }
}
