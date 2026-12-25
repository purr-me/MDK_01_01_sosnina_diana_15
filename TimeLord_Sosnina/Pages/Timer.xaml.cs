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
    /// Логика взаимодействия для Timer.xaml
    /// </summary>
    public partial class Timer : Page
    {
        DispatcherTimer timer = new DispatcherTimer();
        int totalSeconds = 0;

        public Timer()
        {
            InitializeComponent();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            time.Content = "00:00:00";
        }

        private void StartTimer(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled)
            {
                timer.Stop();
                btnStart.Content = "Продолжить";
                return;
            }

            if (totalSeconds == 0)
            {
                int seconds = 0;
                int.TryParse(tbSeconds.Text, out seconds);

                if (seconds <= 0)
                {
                    MessageBox.Show("Введите количество секунд > 0");
                    return;
                }

                totalSeconds = seconds;
                UpdateTime();
            }

            timer.Start();
            btnStart.Content = "Пауза";
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (totalSeconds > 0)
            {
                totalSeconds--;
                UpdateTime();
            }
            else
            {
                timer.Stop();
                btnStart.Content = "Старт";
                MessageBox.Show("Время вышло!");
            }
        }

        private void UpdateTime()
        {
            int hours = totalSeconds / 3600;
            int minutes = (totalSeconds % 3600) / 60;
            int seconds = totalSeconds % 60;

            time.Content = hours.ToString("00") + ":" + minutes.ToString("00") + ":" + seconds.ToString("00");
        }


        private void ResetTimer(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            totalSeconds = 0;
            time.Content = "00:00:00";
            btnStart.Content = "Старт";
        }
    }
}
