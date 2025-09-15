using System;
using System.Collections;
using System.Collections.Generic;
//using System.Drawing;
using System.Windows;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;

namespace physics_engine
{
    internal class Body
    {
        private double mass;
        public  Vector3 resultant_force = new Vector3(0, 0,0);
        public Vector3 velocity = new Vector3(0, 0, 0);
        public Vector3 position;
        private List<Vector3> forces=new List<Vector3>();
        public Ellipse curshape;
        public Point center=new Point(100,100);
        public int id;



        public Body(int width, int height, Point center,int id)
        {
            mass = (double)width/20;
            this.center = center;
            Brush color=Brushes.DarkViolet;
            Random rnd = new Random();
            int col=rnd.Next(0,5);
            this.id = id;
            switch (col)
            {
                case 0:
                    color=Brushes.DarkViolet; break;
                case 1:
                    color = Brushes.DarkBlue; break;
                case 2:
                    color = Brushes.DarkOrange; break;
                case 3:
                    color = Brushes.DarkRed; break;
                case 4:
                    color = Brushes.DarkSlateGray; break;
            }
            curshape = new Ellipse
            {
                Width = width,
                Height = height,
                Stroke = Brushes.Blue,
                StrokeThickness = 0.5,
                Fill = color
            };
            curshape.Tag = this;
            position =new Vector3(0,0,0);
            add_force(new Vector3(0,-9.8f,0));
        }
        public Body(Body b)
        {
            this.mass=b.mass;
            this.center = b.center;
            this.resultant_force=new Vector3(b.resultant_force.X,b.resultant_force.Y,b.resultant_force.Z);
            this.velocity = new Vector3(b.velocity.X,b.velocity.Y,b.velocity.Z);    
            this.position=new Vector3(b.position.X,b.position.Y,b.position.Z);
            this.curshape = new Ellipse
            {
                Width = b.curshape.Width,
                Height = b.curshape.Height,
                Stroke = b.curshape.Stroke,
                StrokeThickness = b.curshape.StrokeThickness,
                Fill = b.curshape.Fill
            };
            this.curshape.Tag = this;

        }

        //public void set_center(int x,int y)
        //{
        //    center = new Point(x, y);
        //}
        public void add_force(Vector3 force)
        {
            forces.Add(force);
            resultant_force += force;
        }


        public void change_postion(float x, float y)
        {
            position.X += x; position.Y += y;
        }
        private Vector3 get_resultant_force()
        {
            Vector3 ret=new Vector3(0,0,0);
            foreach (Vector3 v in forces)
            {
                ret += v;
            }
            return ret;
        }
        private double get_magnitude(Vector3 cur)
        {
            return Math.Sqrt(cur.X * cur.X + cur.Y * cur.Y);
        }
        public void move(float t)
        {
            change_displacement(t);
            change_velocity(t);
      
        }
        private void change_displacement(float t)
        {
            position += velocity * t + resultant_force * t * t * 0.5f;
        }
        private void change_velocity(float t)
        {
            velocity=resultant_force * t + velocity;
        }

        public void revmove(Vector3 normal)
        {
            velocity -= 2 * Vector3.Dot(velocity, normal) * normal;
            if (normal.X != 0) velocity.X *= 0.85f;
            if(normal.Y!=0)velocity.Y *= 0.85f;
            if (normal.Y==1 && Math.Abs(velocity.Y) < (double)0.6)
                velocity.Y =0;
            if (normal.X != 0 && Math.Abs(velocity.X) < (double)0.6)
                velocity.X = 0;
        }



    }
}
