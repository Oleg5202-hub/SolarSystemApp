using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Media;

namespace SolarSystemApp.Models
{
    public class SolarSystemModel
    {
        public Planet Sun { get; set; }
        public ObservableCollection<Planet> Planets { get; set; }
        public double G { get; set; } = 0.0008;

        public SolarSystemModel()
        {
            Initialize();
        }

        public void Initialize()
        {
            Sun = new Planet
            {
                Name = "Sun",
                Mass = 100000,
                Radius = 30,
                Color = Brushes.Gold,
                X = 420,
                Y = 260,
                Vx = 0,
                Vy = 0
            };

            Planets = new ObservableCollection<Planet>();

            AddPlanetPolar("Mercury", 0.33, 6, Brushes.Gray, 60, 0.0);
            AddPlanetPolar("Venus", 4.87, 8, Brushes.Orange, 90, Math.PI / 4);
            AddPlanetPolar("Earth", 5.97, 8, Brushes.DodgerBlue, 120, Math.PI / 2);
            AddPlanetPolar("Mars", 0.64, 7, Brushes.Red, 150, 3 * Math.PI / 4);
            AddPlanetPolar("Jupiter", 1898, 16, Brushes.BurlyWood, 210, Math.PI);
            AddPlanetPolar("Saturn", 568, 14, Brushes.Khaki, 250, 5 * Math.PI / 4);
            AddPlanetPolar("Uranus", 86.8, 12, Brushes.LightSkyBlue, 290, 3 * Math.PI / 2);
            AddPlanetPolar("Neptune", 102, 12, Brushes.RoyalBlue, 330, 7 * Math.PI / 4);
        }

        private void AddPlanetPolar(string name, double mass, double radius, Brush color, double distance, double angle)
        {
            double cx = Sun.X;
            double cy = Sun.Y;
            double x = cx + distance * Math.Cos(angle);
            double y = cy + distance * Math.Sin(angle);
            double v = Math.Sqrt(G * Sun.Mass / distance);
            double tx = -Math.Sin(angle);
            double ty = Math.Cos(angle);

            Planets.Add(new Planet
            {
                Name = name,
                Mass = mass,
                Radius = radius,
                Color = color,
                X = x,
                Y = y,
                Vx = v * tx,
                Vy = v * ty
            });
        }

        public void Update(double dt)
        {
            foreach (var p in Planets)
            {
                double dx = Sun.X - p.X;
                double dy = Sun.Y - p.Y;
                double r2 = dx * dx + dy * dy;
                double r = Math.Sqrt(r2);
                if (r < 1) continue;

                double a = (G * Sun.Mass) / r2;
                double ax = a * (dx / r);
                double ay = a * (dy / r);

                p.Vx += ax * dt;
                p.Vy += ay * dt;

                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;
            }
        }

        public void Reset()
        {
            Initialize();
        }

        public SimulationSnapshot ToSnapshot()
        {
            return new SimulationSnapshot
            {
                Sun = new PlanetSnapshot
                {
                    Name = Sun.Name,
                    Mass = Sun.Mass,
                    Radius = Sun.Radius,
                    Color = Sun.Color.ToString(),
                    X = Sun.X,
                    Y = Sun.Y,
                    Vx = Sun.Vx,
                    Vy = Sun.Vy
                },
                Planets = Planets.Select(pl => new PlanetSnapshot
                {
                    Name = pl.Name,
                    Mass = pl.Mass,
                    Radius = pl.Radius,
                    Color = pl.Color.ToString(),
                    X = pl.X,
                    Y = pl.Y,
                    Vx = pl.Vx,
                    Vy = pl.Vy
                }).ToList()
            };
        }

        public void FromSnapshot(SimulationSnapshot snapshot)
        {
            if (snapshot == null) return;

            Sun = new Planet
            {
                Name = snapshot.Sun.Name,
                Mass = snapshot.Sun.Mass,
                Radius = snapshot.Sun.Radius,
                Color = (SolidColorBrush)new BrushConverter().ConvertFromString(snapshot.Sun.Color),
                X = snapshot.Sun.X,
                Y = snapshot.Sun.Y,
                Vx = snapshot.Sun.Vx,
                Vy = snapshot.Sun.Vy
            };

            Planets = new ObservableCollection<Planet>(
                snapshot.Planets.Select(ps => new Planet
                {
                    Name = ps.Name,
                    Mass = ps.Mass,
                    Radius = ps.Radius,
                    Color = (SolidColorBrush)new BrushConverter().ConvertFromString(ps.Color),
                    X = ps.X,
                    Y = ps.Y,
                    Vx = ps.Vx,
                    Vy = ps.Vy
                })
            );
        }
    }
}