using System;

namespace Lab2
{
    public abstract class Shape
    {
        protected List<Point> _Vertices = new List<Point>();

        public virtual List<Point> Vertices { 
            get { return _Vertices; }
            set { _Vertices = value; }
        }

        public Shape() { }
        public Shape(List<Point> vertices) {
            Vertices = vertices;
        }

        public abstract double Area();

        public virtual double Perimeter() {
            double sum = 0;

            for (int indx = 0; indx < Vertices.Count; indx++) {
                if (indx == Vertices.Count - 1) {
                    double d = Vertices[indx].Distance(Vertices[0]);
                    sum += d;
                    break;
                }
                double dist = Vertices[indx].Distance(Vertices[indx + 1]);
                sum += dist;
            }
            return sum;
        }

        public override string ToString()
        {
            return string.Join(", ", Vertices);
        }
    }
}
