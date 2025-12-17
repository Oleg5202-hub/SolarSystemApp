using System.ComponentModel;
using System.Runtime.CompilerServices;
using SolarSystemApp.Models;
using SolarSystemApp.Utils;

namespace SolarSystemApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private SolarSystemModel solarSystem;

        public SolarSystemModel SolarSystem
        {
            get => solarSystem;
            set
            {
                solarSystem = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            SolarSystem = new SolarSystemModel();
        }

        public void ResetSimulation()
        {
            SolarSystem.Reset();
        }

        public void SaveSimulation()
        {
            var snapshot = SolarSystem.ToSnapshot();
            DataStorage.Save(snapshot);
        }

        public void LoadSimulation()
        {
            var snapshot = DataStorage.Load();
            if (snapshot != null)
            {
                SolarSystem.FromSnapshot(snapshot);
                OnPropertyChanged(nameof(SolarSystem));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
