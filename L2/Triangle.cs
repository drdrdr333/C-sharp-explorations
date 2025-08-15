using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class Triangle : Shape
    {
        public override List<Point> Vertices { 
            get => base._Vertices;
            set {
                if (value.Count != 3) {
                    throw new InvalidListCountException();
                }
                base._Vertices = value;
            }
        }

        public Triangle(Point p1, Point p2, Point p3) : base([p1, p2, p3]) { 
        }
        // Commenting out - for learning only - multiple ways to accomplish
        //public Triangle(Point p1, Point p2, Point p3) : this(new List<Point> { p1, p2, p3}) {
        //}
        public Triangle(List<Point> vertices) : base(vertices) { }

        public override double Area()
        {
            double s = base.Perimeter() / 2;
            double distA = Vertices[0].Distance(Vertices[1]);
            double distB = Vertices[1].Distance(Vertices[2]);
            double distC = Vertices[2].Distance(Vertices[0]);

            double a = s - distA;
            double b = s - distB;
            double c = s - distC;
            double res = s * a * b * c;
            double finalRes = Math.Sqrt(res);

            return finalRes;
        }

        public virtual bool IsScalene() {
            double distA = Vertices[0].Distance(Vertices[1]);
            double distB = Vertices[1].Distance(Vertices[2]);
            double distC = Vertices[2].Distance(Vertices[0]);

            if (distA != distB) {
                if (distB != distC) {
                    if (distC != distA) {
                        return true;
                    }
                }
            }
            return false;
        }

        public virtual bool IsIsosceles() {
            double distA = Vertices[0].Distance(Vertices[1]);
            double distB = Vertices[1].Distance(Vertices[2]);
            double distC = Vertices[2].Distance(Vertices[0]);

            if (Utils.AreRelativelyEqual(distA, distB) && Utils.AreRelativelyEqual(distB, distC)) {
                return true;
            }
            if (Utils.AreRelativelyEqual(distB, distC) && Utils.AreRelativelyEqual(distC, distA)) {
                return true;
            }
            if (Utils.AreRelativelyEqual(distC, distA) && Utils.AreRelativelyEqual(distB, distA)) {
                return true;
            }
            return false;
        }

        public virtual bool IsEquilateral() {
            double distA = Vertices[0].Distance(Vertices[1]);
            double distB = Vertices[1].Distance(Vertices[2]);
            double distC = Vertices[2].Distance(Vertices[0]);

            if (Utils.AreRelativelyEqual(distA, distB)) {
                if (Utils.AreRelativelyEqual(distB, distC)) {
                    if (Utils.AreRelativelyEqual(distC, distA)) {
                        return true;
                    }
                }
            }
            return false;

        }

        public override string ToString()
        {
            string res = $"Triangle: {base.ToString()}";
            return res;
        }
    }
}
