using System;
using System.Collections.Generic;
using System.Text;

namespace SaltsEnemies_Reseasoned
{
    public static class SatelliteCrossovers
    {
        public static void Add()
        {
            AddTo med = new AddTo(Shore.H.Satellite.Medium);
            med.AddRandomGroup("Satellite_EN", "AFlower_EN");
            med.AddRandomGroup("Satellite_EN", "MudLung_EN", "MudLung_EN", "LostSheep_EN");
        }
    }
}
