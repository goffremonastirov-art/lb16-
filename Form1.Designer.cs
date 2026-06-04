using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GeometryFigures;
using System.Drawing;

namespace GeometryFigures
{
    public class Circle : Figure
    {
        private float radius;

        public Circle(float x, float y, float r) : base(x, y)
        {
            radius = r;
        }

        public override void Resize(float newSize)
        {
            radius = newSize;
        }

        public override void Draw(Graphics g)
        {
            g.TranslateTransform(X, Y);
            g.RotateTransform(Angle);

            g.DrawEllipse(Pens.Red, -radius, -radius, radius * 2, radius * 2);

            g.ResetTransform();
        }
    }
}