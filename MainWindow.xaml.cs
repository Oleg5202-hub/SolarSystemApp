using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Controls;
using SolarSystemApp.Models;
using SolarSystemApp.Utils;

namespace SolarSystemApp
{
    public partial class MainWindow : Window
    {
        private SolarSystemModel solarSystem;
        private bool isRunning = false;
        private double zoom = 1.0;

        public MainWindow()
        {
            InitializeComponent();
            solarSystem = new SolarSystemModel();
            CompositionTarget.Rendering += OnRenderFrame;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DrawSolarSystem();
        }

        private void OnRenderFrame(object sender, EventArgs e)
        {
            if (!isRunning) return;
            solarSystem.Update(0.5);
            DrawSolarSystem();
        }

        private void DrawSolarSystem()
        {
            SolarSystemCanvas.Children.Clear();

            Ellipse sunShape = new Ellipse
            {
                Width = solarSystem.Sun.Radius * 2 * zoom,
                Height = solarSystem.Sun.Radius * 2 * zoom,
                Fill = solarSystem.Sun.Color
            };
            Canvas.SetLeft(sunShape, solarSystem.Sun.X * zoom - solarSystem.Sun.Radius * zoom);
            Canvas.SetTop(sunShape, solarSystem.Sun.Y * zoom - solarSystem.Sun.Radius * zoom);
            SolarSystemCanvas.Children.Add(sunShape);

            foreach (var planet in solarSystem.Planets)
            {
                Ellipse planetShape = new Ellipse
                {
                    Width = planet.Radius * 2 * zoom,
                    Height = planet.Radius * 2 * zoom,
                    Fill = planet.Color
                };
                Canvas.SetLeft(planetShape, planet.X * zoom - planet.Radius * zoom);
                Canvas.SetTop(planetShape, planet.Y * zoom - planet.Radius * zoom);
                SolarSystemCanvas.Children.Add(planetShape);
            }
        }

        private void Start_Click(object sender, RoutedEventArgs e) => isRunning = true;
        private void Pause_Click(object sender, RoutedEventArgs e) => isRunning = false;

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            solarSystem.Reset();
            DrawSolarSystem();
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            zoom *= 1.2;
            DrawSolarSystem();
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            zoom /= 1.2;
            DrawSolarSystem();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var snapshot = solarSystem.ToSnapshot();
            DataStorage.Save(snapshot);
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            var snapshot = DataStorage.Load();
            if (snapshot != null)
            {
                solarSystem.FromSnapshot(snapshot);
                DrawSolarSystem();
            }
        }
    }
}
