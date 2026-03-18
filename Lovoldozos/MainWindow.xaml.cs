using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Lovoldozos;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    Ellipse e1 = new Ellipse();
    DispatcherTimer timer_golyo = new DispatcherTimer();
    DispatcherTimer timer_szorny = new DispatcherTimer();
    string lastkey="";
    Random rnd = new Random();
    DispatcherTimer lo_timer = new DispatcherTimer();
    DispatcherTimer ujratolt_timer = new DispatcherTimer();
    public bool lo = false;
    public bool ujratolt = false;

    public MainWindow()
    {
        InitializeComponent();       

        timer_golyo.Interval = TimeSpan.FromMilliseconds(20);
        timer_golyo.Tick += Timer_golyo_Tick;

        timer_szorny.Interval = TimeSpan.FromMilliseconds(20);
        timer_szorny.Tick += Timer_szorny_Tick;
        timer_szorny.Start();

        PisztolyAlapbeallitas();
        GolyoAlapbeallitas();
        SzornyAlapbeallitas();
    }

    private void Timer_szorny_Tick(object? sender, EventArgs e)
    {
        Canvas.SetLeft(szorny, Canvas.GetLeft(szorny) - 2);
        if (Canvas.GetLeft(szorny)<10)
        {
            MessageBox.Show("A zombi nyert!");
            Application.Current.Shutdown();
        }

    }

    private bool Ellenor()
    {
        bool vizszintesFedes = false;
        bool fuggolegesFedes = false;
        if (Canvas.GetLeft(e1) <= Canvas.GetLeft(szorny) && Canvas.GetLeft(e1)+e1.Width >= Canvas.GetLeft(szorny))
        {
            vizszintesFedes = true;
        }
        if (Canvas.GetTop(e1) <= Canvas.GetTop(szorny) && Canvas.GetTop(e1) + e1.Height >= Canvas.GetTop(szorny))
        {
            fuggolegesFedes = true;
        }
        if (Canvas.GetTop(szorny) <= Canvas.GetTop(e1) && Canvas.GetTop(szorny) + szorny.Height >= Canvas.GetTop(e1))
        {
            fuggolegesFedes = true;
        }


        if (vizszintesFedes && fuggolegesFedes)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void Timer_golyo_Tick(object? sender, EventArgs e)
    {
        Canvas.SetLeft(e1, Canvas.GetLeft(e1) + 10);        
        if (Canvas.GetLeft(e1) > win.ActualWidth-50)
        {
            canvas.Children.Remove(e1);            
        }
        if (Ellenor())
        {
            canvas.Children.Remove(e1);
            canvas.Children.Remove(szorny);
            SzornyAlapbeallitas();
        }
    }

    private void PisztolyAlapbeallitas()
    {
        Canvas.SetLeft(r1, 0);
        Canvas.SetTop(r1, 200);                
    }

    private void SzornyAlapbeallitas()
    {
        if (!canvas.Children.Contains(szorny))
        {
            canvas.Children.Add(szorny);
        }
        Canvas.SetLeft(szorny, 700);
        Canvas.SetTop(szorny, rnd.Next(0,500));
    }

    private void GolyoAlapbeallitas()
    {
        e1.Width = 16;
        e1.Height = 16;
        e1.Fill = Brushes.Black;
        Canvas.SetTop(e1, Canvas.GetTop(r1) + 2);
        Canvas.SetLeft(e1, Canvas.GetLeft(r1) + r1.Width);
        canvas.Children.Add(e1);
        e1.Visibility = Visibility.Hidden;
    }

    private void Lo_timer_Tick(object? sender, EventArgs e)
    {
        int tolteny = 30;
        if (ujratolt) return;
        
        if (tolteny <= 0)
        {
            Ujratoltes();
            return;
        }
        Lo();
        tolteny--;
    }

    private void Lo()
    {
        Ellipse bullet = new Ellipse();
        bullet.Width = 10;
        bullet.Height = 10;
        bullet.Fill = Brushes.Black;

        Canvas.SetTop(bullet, Canvas.GetTop(r1) + 5);
        Canvas.SetLeft(bullet, Canvas.GetLeft(r1) + r1.Width);

        canvas.Children.Add(bullet);
    }

    private void Ujratoltes()
    {
        ujratolt = true;
        lo_timer.Stop();
        ujratolt_timer.Start();
    }

    private void ReloadTimer_Tick(object? sender, EventArgs e)
    {
        int tolteny = 30;
        ujratolt = false;
        ujratolt_timer.Stop();

        if (lo)
            lo_timer.Start();
    }

    private void win_KeyDown(object sender, KeyEventArgs e)
    {        
        if (e.Key == Key.Up)
        {
            Canvas.SetTop(r1, Canvas.GetTop(r1) - 10);
            if (lastkey!="Space")
            {
                Canvas.SetTop(e1, Canvas.GetTop(e1) - 10);
            }            
        }
        if (e.Key == Key.Down)
        {
            Canvas.SetTop(r1, Canvas.GetTop(r1) + 10);
            if (lastkey!="Space")
            {
                Canvas.SetTop(e1, Canvas.GetTop(e1) + 10);
            }            
        }
        if (e.Key == Key.Space)
        {
            lastkey = "Space";
            lo_timer.Interval = TimeSpan.FromMilliseconds(100);
            lo_timer.Tick += Lo_timer_Tick;
            ujratolt_timer.Interval = TimeSpan.FromSeconds(2);
            ujratolt_timer.Tick += ReloadTimer_Tick;

            lo = true;
            if (!lo_timer.IsEnabled && !ujratolt)
            {
                lo_timer.Start();
            }

            e1.Visibility = Visibility.Visible;
            timer_golyo.Start();
        }
    }
}