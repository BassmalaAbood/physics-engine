using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Windows.Threading;
using Nito.Collections;
using System.Numerics;
using System.Diagnostics.CodeAnalysis;

namespace physics_engine
{
    internal class ControlMotion
    {
        private List<Body> shapes = new List<Body>();
        private DispatcherTimer timer = new DispatcherTimer();

        private float timestep = 15.0f;
        public static int ppm = 100;
        bool isDragging=false;
        private Point lastpos;
        Point mousePosition;
        private Canvas MainCanvas;
        private Body curbody;
        private const int initialwidth = 784;
        private const int initialheight = 411;
        private int id = 0;
        public ControlMotion()
        {
            timer.Interval = TimeSpan.FromMilliseconds(timestep);
            timer.Tick += motion;
            timer.Start();
            int cnt = 2;
            

        }


        public void set_canvas(Canvas MainCanvas)
        {
            this.MainCanvas = MainCanvas;
            fill_shapes();
        }

        private void fill_shapes(int cnt=2)
        {  
            for (int idx = 0; idx < cnt; idx++)
            {
                add_shape();
            }
        }
        private void motion(object sender, EventArgs e)
        {
            
            foreach (Body b in shapes)
            {
                b.move(timestep/1000);
                check_collision();

            }
            CenterBall();
            check_collision();
        }
        private bool valid_move(Body cur)
        {
            for (int j = 0; j < shapes.Count; j++)
            {
                if (shapes[j].id==cur.id)
                    continue;

                double newcenterx = MainCanvas.ActualWidth * cur.center.X / initialwidth;
                double newcentery = MainCanvas.ActualHeight * cur.center.Y / initialheight;

                double cx1 = newcenterx - cur.position.X * ppm;
                double cy1 = newcentery - cur.position.Y * ppm;

                newcenterx = MainCanvas.ActualWidth * shapes[j].center.X / initialwidth;
                newcentery = MainCanvas.ActualHeight * shapes[j].center.Y / initialheight;

                double cx2 = newcenterx - shapes[j].position.X * ppm;
                double cy2 = newcentery - shapes[j].position.Y * ppm;

                if (Math.Sqrt((cx1 - cx2) * (cx1 - cx2) + (cy1 - cy2) * (cy1 - cy2)) <=
                    (cur.curshape.Height / 2 + shapes[j].curshape.Height / 2))
                {

                    return false;
                }
            }
            return true;
        }
        private void check_collision()
        {
            for (int i = 0; i < shapes.Count; i++)
            {
                for (int j = i + 1; j < shapes.Count; j++)
                {


                    double newcenterx = MainCanvas.ActualWidth * shapes[i].center.X / initialwidth;
                    double newcentery = MainCanvas.ActualHeight * shapes[i].center.Y / initialheight;

                    double cx1 = newcenterx - shapes[i].position.X*ppm;
                    double cy1 = newcentery  - shapes[i].position.Y * ppm;

                    newcenterx = MainCanvas.ActualWidth * shapes[j].center.X / initialwidth;
                    newcentery = MainCanvas.ActualHeight * shapes[j].center.Y / initialheight;

                    double cx2 = newcenterx - shapes[j].position.X * ppm;
                    double cy2 = newcentery  - shapes[j].position.Y * ppm;

                    if (Math.Sqrt((cx1 - cx2) * (cx1 - cx2) + (cy1 - cy2) * (cy1 - cy2)) <=
                        ((shapes[i].curshape.Height / 2) + (shapes[j].curshape.Height / 2)))
                    {
                        
                        collision(shapes[i], shapes[j]);

                    }
                }
            }

        }
        public void CenterBall()
        {

            for(int i=0;i<shapes.Count; i++)
            {
                Body curshape=shapes[i];

                double newcenterx = MainCanvas.ActualWidth * curshape.center.X / initialwidth;
                double newcentery = MainCanvas.ActualHeight * curshape.center.Y / initialheight;

                double centerX =newcenterx -curshape.curshape.Height/2 - curshape.position.X * ppm;
                double centerY = newcentery - curshape.curshape.Height / 2 - curshape.position.Y * ppm;

                if (centerY >= MainCanvas.ActualHeight - curshape.curshape.Height)
                {
                    centerY = MainCanvas.ActualHeight - curshape.curshape.Height;
                    curshape.position.Y = (float)(newcentery - centerY- curshape.curshape.Height / 2) / ppm;

                    curshape.revmove(new Vector3(0, 1, 0));
                }
                if (centerY <= 0)
                {
                    centerY = 0;
                    curshape.position.Y = (float)(newcentery - centerY - curshape.curshape.Height / 2) / ppm;

                    curshape.revmove(new Vector3(0, -1, 0));
                }


                if (centerX >= MainCanvas.ActualWidth - curshape.curshape.Width)
                {
                    centerX = MainCanvas.ActualWidth - curshape.curshape.Width;
                    curshape.position.X = (float)(newcenterx - centerX- curshape.curshape.Height / 2) / ppm;
                    curshape.revmove(new Vector3(-1, 0, 0));
                }

                if (centerX <= 0)
                {
                    centerX = 0;

                    curshape.position.X = (float)(newcenterx - centerX- curshape.curshape.Height / 2) / ppm;
                    curshape.revmove(new Vector3(1, 0, 0));
                }
                Canvas.SetLeft(curshape.curshape, centerX);
                Canvas.SetTop(curshape.curshape, centerY);
            }

        }

        public void add_shape()
        {
            Random rnd = new Random();
            int rad;
            rad = rnd.Next(10, 41);
            List<int> median = new List<int>();
            for (int i = rad+1; i < initialheight - rad; i++)
            {
                bool found1 = false;
                for (int j = rad+1; j < initialwidth - rad; j++)
                {
                    bool found2 = true;
                    foreach(Body b in shapes)
                    {
                        double newcenterx = MainCanvas.ActualWidth * b.center.X / initialwidth;
                        double newcentery = MainCanvas.ActualHeight * b.center.Y / initialheight;

                        double centerX = newcenterx - b.position.X * ppm;
                        double centerY = newcentery - b.position.Y * ppm;

                        double curcenterx = MainCanvas.ActualWidth * j / initialwidth;
                        double curcentery = MainCanvas.ActualHeight * i / initialheight;
                        if (MainCanvas.ActualHeight == 0)
                        {
                            centerX = b.center.X;
                            centerY = b.center.Y;
                            curcenterx = j;
                            curcentery = i;
                        }

                        if (Math.Sqrt((centerX- curcenterx) * (centerX - curcenterx) +
                            (centerY - curcentery) * (centerY - curcentery)) <
                            (b.curshape.Height / 2) + (rad)+5)
                        {
                            found2 = false;
                            break;
                        }
                    }
                    if (found2)
                    {
                        found1 = true;
                        median.Add(j);
                    }
                }
                if (found1)
                {
                    int medidx = median.Count / 2;
                    Body temp = new Circle(rad * 2, new Point(median[medidx], i),id++);
                    shapes.Add(temp);
                    CenterBall();
                    MainCanvas.Children.Add(temp.curshape);
                    temp.curshape.MouseLeftButtonDown += mouse_down;
                    temp.curshape.MouseMove += mouse_move;
                    temp.curshape.MouseLeftButtonUp += mouse_up;
                    median.Clear();
                    return;
                }

            }
            MessageBox.Show("sorry you can't add more balls ,try to maximize the window");
        }
        private void mouse_down(object sender, MouseButtonEventArgs e)
        {
            Ellipse el=sender as Ellipse;
            curbody = el.Tag as Body;
            isDragging = true;
            mousePosition = e.GetPosition(MainCanvas);
            curbody.curshape.CaptureMouse();
            curbody.velocity *= 0;
            curbody.resultant_force *= 0;
        }

        private void mouse_move(object sender, MouseEventArgs e)
        {
            if (curbody!=null && isDragging)
            {
                check_collision();
                lastpos = new Point(curbody.position.X,curbody.position.Y);
                Point currentPos = e.GetPosition(MainCanvas);
                double offsetX = currentPos.X - mousePosition.X;
                double offsetY = currentPos.Y - mousePosition.Y;

                double newLeft = Canvas.GetLeft(curbody.curshape) + offsetX;
                double newTop = Canvas.GetTop(curbody.curshape) + offsetY;

                Canvas.SetLeft(curbody.curshape, newLeft);
                Canvas.SetTop(curbody.curshape, newTop);


                mousePosition = currentPos;
                curbody.change_postion((float)-offsetX/ppm,(float)-offsetY/ppm);

                
            }
        }

        private void mouse_up(object sender, MouseButtonEventArgs e)
        {
            isDragging= false;
            curbody.curshape.ReleaseMouseCapture();
            curbody.resultant_force.Y = -9.8f;

            curbody.velocity.X = (float)(curbody.position.X*ppm - lastpos.X*ppm);
            curbody.velocity.Y = (float)(curbody.position.Y * ppm - lastpos.Y*ppm);


        }

        private void swap(ref float a,ref float b)
        {
            float c = a;
            a = b;
            b = c;
        }
        private void collision(Body b1, Body b2)
        {
            if (isDragging)
            {
                curbody.velocity.X = (float)(curbody.position.X * ppm - lastpos.X * ppm);
                curbody.velocity.Y = (float)(curbody.position.Y * ppm - lastpos.Y * ppm);
            }
            Vector3 normal = Vector3.Normalize(b2.position - b1.position);
            Vector3 tangent= new Vector3(-normal.Y,normal.X,0) ;
            float vb1n= Vector3.Dot(b1.velocity, normal);
            float vb1t = Vector3.Dot(b1.velocity, tangent);

            float vb2n = Vector3.Dot(b2.velocity, normal);
            float vb2t = Vector3.Dot(b2.velocity, tangent);

            swap(ref vb1n, ref vb2n);
            b1.velocity=vb1n*normal+vb1t*tangent;
            b2.velocity = vb2n * normal + vb2t * tangent;

            if(isDragging)
                curbody.velocity = Vector3.Zero;
        }
    }
}
