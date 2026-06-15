using System;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Threading;
using System.IO;
namespace Abdrimowa_L
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private double _x = 230; 
        private double _y = 80;
        private string _buttonText = "Старт";
        private bool _isRunning = false;

        private readonly DispatcherTimer _timer;
        private double _angle = 0;

        public double X { get => _x; set { _x = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("X")); } }
        public double Y { get => _y; set { _y = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Y")); } }
        public string ButtonText { get => _buttonText; set { _buttonText = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ButtonText")); } }

        public ICommand ToggleCommand { get; }

        public MainViewModel()
        {
            ToggleCommand = new SimpleCommand(Toggle);

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(20);
            _timer.Tick += TimerTick;
        }

        private void Toggle()
        {
            if (_isRunning)
            {
                _timer.Stop();
                ButtonText = "Старт";
            }
            else
            {
                _timer.Start();
                ButtonText = "Стоп";

                File.AppendAllText("logs.txt", DateTime.Now.ToString() + Environment.NewLine);
            }
            _isRunning = !_isRunning;
        }

        private void TimerTick(object sender, EventArgs e)
        {
            _angle += 0.05; 

            X = 230 + 100 * Math.Cos(_angle);
            Y = 130 + 100 * Math.Sin(_angle);
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public class SimpleCommand : ICommand
    {
        private readonly Action _action;
        public SimpleCommand(Action action) => _action = action;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _action();
        public event EventHandler CanExecuteChanged;
    }
}