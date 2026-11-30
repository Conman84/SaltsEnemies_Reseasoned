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

            med.AddRandomGroup("Satellite_EN", "Pinano_EN", "Minana_EN");
            med.AddRandomGroup("Satellite_EN", "Pinano_EN", "MudLung_EN");
            if (SaltsReseasoned.trolling > 50) med.AddRandomGroup("Satellite_EN", "Pinano_EN", Jumble.Unstable);
            else med.AddRandomGroup("Satellite_EN", "Pinano_EN", Jumble.Yellow);

            med.AddRandomGroup("Satellite_EN", "Wall_EN", "Wall_EN");

            if (SaltsReseasoned.silly > 50) med.AddRandomGroup("Satellite_EN", "ToyUfo_EN", "Flarblet_EN");
            else med.AddRandomGroup("Satellite_EN", "ToyUfo_EN", "NobodyGrave_EN");
            
            med.AddRandomGroup("Satellite_EN", "DeadPixel_EN", "DeadPixel_EN", "LostSheep_EN");

            if (SaltsReseasoned.trolling > 50) med.AddRandomGroup("Satellite_EN", "LittleBeak_EN", "Flarblet_EN");
            else med.AddRandomGroup("Satellite_EN", "LittleBeak_EN", "Arceles_EN");


        }
    }
}
