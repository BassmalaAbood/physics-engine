using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace physics_engine
{
    public partial class MainWindow : Window
    {
        ControlMotion control=new ControlMotion();

        public MainWindow()
        {
            InitializeComponent();
            control.set_canvas(MainCanvas);


        }

        
        private void MainCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            control.CenterBall();   
        }
        private void SizeChanged(object sender, SizeChangedEventArgs e)
        {
            control.CenterBall();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            control.add_shape();
        }
    }
}




