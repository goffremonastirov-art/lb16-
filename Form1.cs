using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace GeometryFigures
{
    public class Figure
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Angle { get; set; }

        public Figure()
        {
            X = 0;
            Y = 0;
            Angle = 0;
        }

        public Figure(float x, float y)
        {
            X = x;
            Y = y;
            Angle = 0;
        }

        public virtual void Move(float dx, float dy)
        {
            X += dx;
            Y += dy;
        }

        public virtual void Rotate(float angle)
        {
            Angle += angle;
        }

        public virtual void Resize(float factor)
        {
        }

        public virtual void Draw(Graphics g)
        {
        }
    }
}