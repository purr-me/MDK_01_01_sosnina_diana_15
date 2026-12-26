using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

namespace TimeLord_Sosnina.Pages
{
    /// <summary>
    /// Логика взаимодействия для Stopwatch.xaml
    /// </summary>
    public partial class Stopwatch : Page
    {

        public DispatcherTimer dispatcherTimer = new DispatcherTimer();
        public float full_second = 0;
        public bool start_stopwatch = false;

        public Stopwatch()
        {
            InitializeComponent();

            dispatcherTimer.Tick += TimerSecond;
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
        }

        private void TimerSecond(object sender, EventArgs e)
        {
            full_second++;

            float hours = (int)(full_second / 60 / 60);
            float minutes = (int)(full_second / 60) - (hours * 60);
            float seconds = full_second - (hours * 60 * 60) - (minutes * 60);

            string s_seconds = seconds.ToString();
            if (seconds < 10) s_seconds = "0" + seconds;

            string s_minuts = minutes.ToString();
            if (minutes < 10) s_minuts = "0" + minutes;

            string s_hours = hours.ToString();
            if (hours < 10) s_hours = "0" + hours;

            time.Content = s_hours + ":" + s_minuts + ":" + s_seconds;
        }

        private void StartStopwatch(object sender, RoutedEventArgs e)
        {
            if (start_stopwatch == false)
            {
                full_second = 0;
                dispatcherTimer.Start();
                start_stopwatch = true;
                start.Content = "Стоп";
            }
            else
            {
                dispatcherTimer.Stop();
                start_stopwatch = false;
                start.Content = "Начать";
            }

        }

        float predSec = 0;
        private void AddInterval(object sender, RoutedEventArgs e)
        {
            float interval = full_second - predSec;

            float hours = interval / 3600;
            float minutes = (interval % 3600) / 60;
            float seconds = interval % 60;

            lvIntervals.Items.Add(hours.ToString("00") + ":" + minutes.ToString("00") + ":" + seconds.ToString("00"));

            predSec = full_second;
        }
    }
}
