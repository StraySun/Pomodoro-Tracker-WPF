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

namespace Pomodoro_Tracker_WPF
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int countEndTime = 0;
        private DispatcherTimer _timer;
        private TimeSpan _timeSpan;
        private int countWorkedTime = 0;
        private int countRestTime = 0;

        private int defWorkTime = 1500; //in sec (1500/60=25)
        private int defRestTime = 300; // in sec (300/60=5)
        private int testWorkTime = 5; // in sec
        private int testRestTime = 4; // in sec
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            // Reduce the time by 1 second (for the countdown timer)
            _timeSpan = _timeSpan.Subtract(TimeSpan.FromSeconds(1));

            TimerLabel.Content = _timeSpan.ToString(@"mm\:ss");

            if (_timeSpan.TotalSeconds == 0 && countEndTime % 2 == 0)
            {
                countEndTime++;
                RestTime();
                StartStopBtn.Content = "Stop timer";
                RestartBtn.Content = "Restart timer";
                _timer.Start();
            }
            else if (_timeSpan.TotalSeconds == 0 && countEndTime % 2 == 1)
            {
                countEndTime++;
                WorkTime();
                StartStopBtn.Content = "Stop timer";
                RestartBtn.Content = "Restart timer";
                _timer.Start();
            }
        }
        private void WorkTime()
        {
            _timer.Stop();
            //_timeSpan = TimeSpan.FromSeconds(defWorkTime); // def: 1500s (25min)
            _timeSpan = TimeSpan.FromSeconds(testWorkTime); //test
            StartStopBtn.Content = "WORK TIIIME!!!";
            RestartBtn.Content = "WORK TIIIME!!!";
            TimerLabel.Content = _timeSpan.ToString(@"mm\:ss");
            WorkRestTb.Text = "Work";
            WorkRestTb.Foreground = Brushes.Red;

            countRestTime++; Stats();

            MessageBox.Show(
    "Time to stretch! You've been resting for 5 minutes.",
    "Health Reminder",
    MessageBoxButton.OK,
    MessageBoxImage.Warning // Use a warning icon
    );
        }

        private void RestTime()
        {
            _timer.Stop();
            //_timeSpan = TimeSpan.FromSeconds(defRestTime); // def: 300s (5min)
            _timeSpan = TimeSpan.FromSeconds(testRestTime); //test
            StartStopBtn.Content = "REST TIIIME!!!";
            RestartBtn.Content = "REST TIIIME!!!";
            TimerLabel.Content = _timeSpan.ToString(@"mm\:ss");
            WorkRestTb.Text = "Rest";
            WorkRestTb.Foreground = Brushes.Green;

            countWorkedTime++; Stats();

            MessageBox.Show(
    "Time to stretch! You've been working for 25 minutes.",
    "Health Reminder",
    MessageBoxButton.OK,
    MessageBoxImage.Warning // Use a warning icon
    );
        }

        private void Stats()
        {
            WorkedTb.Text = $"Worked: {countWorkedTime} time";
            RestedTb.Text = $"Rested: {countRestTime} time";
            int total = countRestTime + countWorkedTime;
            TotalWRTb.Text = $"Total: {total} time";
        }
        private void StartStopBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_timer == null)
            {
                // Set the interval to 25 minutes (25 sec to demonstrate)
                //_timeSpan = TimeSpan.FromSeconds(defWorkTime); // def: 1500s (25min)
                _timeSpan = TimeSpan.FromSeconds(testWorkTime); //test

                _timer = new DispatcherTimer();
                _timer.Interval = TimeSpan.FromSeconds(1); // The interval is 1 second
                _timer.Tick += Timer_Tick;
                WorkRestTb.Text = "Work";
                WorkRestTb.Foreground= Brushes.Red;
                RestartBtn.IsEnabled = true;
            }
            if (_timer.IsEnabled)
            {
                _timer.Stop();
                StartStopBtn.Content = "Start timer";
            }
            else
            {
                if (WorkRestTb.Text == "Work/Rest")
                {
                    WorkRestTb.Text = "Work";
                    WorkRestTb.Foreground = Brushes.Red;
                }
                _timer.Start();
                StartStopBtn.Content = "Stop timer";
            }
        }

        private void RestartBtn_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            StartStopBtn.Content = "Start timer";
            //_timeSpan = TimeSpan.FromSeconds(defWorkTime); // def: 1500s (25min)
            _timeSpan = TimeSpan.FromSeconds(testWorkTime); //test
            WorkRestTb.Text = "Work/Rest";
            WorkRestTb.Foreground = Brushes.RoyalBlue;
            TimerLabel.Content = _timeSpan.ToString(@"mm\:ss");

            countRestTime = 0; countWorkedTime = 0; Stats();
        }

        private void TimeSettingsChks_Click(object sender, RoutedEventArgs e)
        {
            bool isEnabled = TimeSettingsChks.IsChecked == true;
            TimeSettings.IsEnabled = isEnabled;
        }

        private void NumberTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            // Проверяем, являются ли все вводимые символы цифрами
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void NumberTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            // Запрещаем вставку текста, если в нем есть не цифры
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!text.All(char.IsDigit))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }
        private void Sub()
        {
            int newWorkMinutes = int.Parse(newDefMinutesWork.Text) * 60;
            int newWorkSeconds = int.Parse(newDefSecondsWork.Text);
            int newRestMinutes = int.Parse(newDefMinutesRest.Text) * 60;
            int newRestSeconds = int.Parse(newDefSecondsRest.Text);

            defWorkTime = newWorkMinutes + newWorkSeconds;
            defRestTime = newRestMinutes + newRestSeconds;

            testWorkTime = newWorkMinutes + newWorkSeconds;
            testRestTime = newRestMinutes + newRestSeconds;
        }
        private void SubmitDefTimeBtn_Click(object sender, RoutedEventArgs e)
        {
            Sub();
        }
        private void ResetDefTimeBtn_Click(object sender, RoutedEventArgs e)
        {
            //work
            newDefMinutesWork.Text = "25";
            newDefSecondsWork.Text = "0";
            //rest
            newDefMinutesRest.Text = "5";
            newDefSecondsRest.Text = "0";
            Sub();
        }
    }
}
