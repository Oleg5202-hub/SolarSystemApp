using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace SolarSystemApp.Models
{
    public class Planet : INotifyPropertyChanged
    {
        private string _name;
        private double _mass;
        private double _radius;
        private Brush _color;
        private double _x;
        private double _y;
        private double _vx;
        private double _vy;

        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public double Mass { get => _mass; set { _mass = value; OnPropertyChanged(); } }
        public double Radius { get => _radius; set { _radius = value; OnPropertyChanged(); } }
        public Brush Color { get => _color; set { _color = value; OnPropertyChanged(); } }
        public double X { get => _x; set { _x = value; OnPropertyChanged(); } }
        public double Y { get => _y; set { _y = value; OnPropertyChanged(); } }
        public double Vx { get => _vx; set { _vx = value; OnPropertyChanged(); } }
        public double Vy { get => _vy; set { _vy = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
