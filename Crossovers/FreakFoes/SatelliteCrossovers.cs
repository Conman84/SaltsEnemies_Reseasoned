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

            med.AddRandomGroup("Satellite_EN", "Sinker_EN");

            if (SaltsReseasoned.silly > 50) med.AddRandomGroup("Satellite_EN", "2009_EN", "Windle_EN");
            else med.AddRandomGroup("Satellite_EN", "2009_EN", "Arceles_EN");

            med.SimpleAddGroup(1, "Satellite_EN", 2, "Waltz_EN");

            if (SaltsReseasoned.rando > 50) med.AddRandomGroup("Satellite_EN", "VoiceTrumpet_EN", "MudLung_EN");
            med.AddRandomGroup("Satellite_EN", "VoiceTrumpet_EN", "Papereater_EN");

            if (SaltsReseasoned.trolling > 50) med.AddRandomGroup("Satellite_EN", "Jabberwocky_EN", "TortureMeNot_EN");
            else med.AddRandomGroup("Satellite_EN", "Jabberwocky_EN", "Skyloft_EN");

            if (SaltsReseasoned.silly > 50) med.AddRandomGroup("Satellite_EN", "Papereater_EN", Jumble.Red);
            else med.AddRandomGroup("Satellite_EN", "Papereater_EN", Enemies.Mungling);

            if (SaltsReseasoned.rando > 50) med.AddRandomGroup("Satellite_EN", "Hauntling_EN", Enemies.Mungling);
            else med.AddRandomGroup("Satellite_EN", "Hauntling_EN", "MudLung_EN");

                AddTo hard = new AddTo(Shore.H.Satellite.Hard);
            if (SaltsReseasoned.trolling > 50) hard.AddRandomGroup("Satellite_EN", "AFlower_EN", Spoggle.Yellow);
            else hard.AddRandomGroup("Satellite_EN", "AFlower_EN", Spoggle.Blue);

            hard.AddRandomGroup("Satellite_EN", "Pinano_EN", "Pinano_EN");
            hard.AddRandomGroup("Satellite_EN", "Pinano_EN", "FlaMinGoa_EN");

            hard.AddRandomGroup("Satellite_EN", "Sinker_EN", "Windle_EN");
            hard.AddRandomGroup("Satellite_EN", "Sinker_EN", "Arceles_EN");

            if (SaltsReseasoned.silly < 33) hard.AddRandomGroup("Satellite_EN", "ToyUfo_EN", "2009_EN");
            else if (SaltsReseasoned.silly < 67) hard.AddRandomGroup("Satellite_EN", "ToyUfo_EN", "Papereater_EN");
            else hard.AddRandomGroup("Satellite_EN", "2009_EN", "Papereater_EN");

            if (SaltsReseasoned.trolling > 50) hard.AddRandomGroup("Satellite_EN", "ToyUfo_EN", "VoiceTrumpet_EN");
            else hard.AddRandomGroup("Satellite_EN", "2009_EN", "VoiceTrumpet_EN");

            hard.AddRandomGroup("Satellite_EN", "DeadPixel_EN", "DeadPixel_EN", Jumble.Red);

            hard.AddRandomGroup("Satellite_EN", "LittleBeak_EN", "LittleBeak_EN");

            hard.SimpleAddGroup(1, "Satellite_EN", 3, "Waltz_EN");

            if (SaltsReseasoned.trolling < 50) hard.AddRandomGroup("Satellite_EN", "Jabberwocky_EN", Spoggle.Yellow);
            else hard.AddRandomGroup("Satellite_EN", "Jabberwocky_EN", Spoggle.Blue);

            if (SaltsReseasoned.rando > 50) hard.AddRandomGroup("Satellite_EN", "AFlower_EN", Spoggle.Unstable);
            else hard.AddRandomGroup("Satellite_EN", "Jabberwocky_EN", Spoggle.Unstable);

            med = new AddTo(Shore.H.Angler.Med);
            med.AddRandomGroup("AFlower_EN", "Satellite_EN");
            med.AddRandomGroup("AFlower_EN", "Satellite_EN", "LostSheep_EN");

            hard = new AddTo(Shore.H.Angler.Hard);
            hard.AddRandomGroup("AFlower_EN", "Satellite_EN", "Pinano_EN");
            hard.AddRandomGroup("AFlower_EN", "Satellite_EN", "Surimi_EN");
            hard.AddRandomGroup("AFlower_EN", "Satellite_EN", "Keko_EN", "Keko_EN");

            hard = new AddTo(Shore.H.Camera.Hard);
            hard.AddRandomGroup(Enemies.Camera, "Satellite_EN", Jumble.Red);
            hard.AddRandomGroup(Enemies.Camera, "Satellite_EN", Enemies.Mungling);

            hard = new AddTo(Shore.H.Warbird.Hard);
            hard.AddRandomGroup("Warbird_EN", "Satellite_EN", Jumble.Red);
            hard.AddRandomGroup("Warbird_EN", "Satellite_EN", "TortureMeNot_EN", "TortureMeNot_EN");

            med = new AddTo(Shore.H.Clione.Med);
            med.AddRandomGroup("Clione_EN", "Satellite_EN", "LostSheep_EN");

            hard = new AddTo(Shore.H.Clione.Hard);
            hard.AddRandomGroup("Clione_EN", "Satellite_EN", Jumble.Red);

            med = new AddTo(Shore.H.Sinker.Med);
            med.AddRandomGroup("Sinker_EN", "Satellite_EN");

            hard = new AddTo(Shore.H.Sinker.Hard);
            hard.AddRandomGroup("Sinker_EN", "Satellite_EN", "Skyloft_EN");
            hard.AddRandomGroup("Sinker_EN", "Satellite_EN", "Flarblet_EN");

            hard = new AddTo(Shore.H.Amalga.Hard);
            hard.AddRandomGroup("33_EN", "Satellite_EN", "Wall_EN");
            
        }
    }
}
