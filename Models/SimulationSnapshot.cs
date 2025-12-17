using System.Collections.Generic;

namespace SolarSystemApp.Models
{
    public class SimulationSnapshot
    {
        public PlanetSnapshot Sun { get; set; }
        public List<PlanetSnapshot> Planets { get; set; }
    }

    public class PlanetSnapshot
    {
        public string Name { get; set; }
        public double Mass { get; set; }
        public double Radius { get; set; }
        public string Color { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Vx { get; set; }
        public double Vy { get; set; }
    }
}
