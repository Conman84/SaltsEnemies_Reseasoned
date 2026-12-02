using SaltsEnemies_Reseasoned;
using System;
using System.Collections.Generic;
using System.Text;

namespace SaltEnemies_Reseasoned
{
    public static class ChiitoCrossoversRecovery
    {
        public static void Add()
        {
            AddTo med = new AddTo(Shore.H.Chiito.Med);
            med.AddRandomGroup("Chiito_EN", "Surimi_EN", "Surimi_EN", "Snaurce_EN");
            med.AddRandomGroup("Chiito_EN", "Surimi_EN", "Surimi_EN", Jumble.Unstable);
            med.AddRandomGroup("Chiito_EN", "SandSifter_EN", Enemies.Mungling);
            med.AddRandomGroup("Chiito_EN", "Asterism_EN", "Asterism_EN");
            med.AddRandomGroup("Chiito_EN", Enemies.Penguin, Enemies.Mungling);
            med.AddRandomGroup("Chiito_EN", "DryBait_EN", "Pinano_EN", "Pinano_EN");
            med.AddRandomGroup("Chiito_EN", "HatTrick_EN", "2009_EN");
            med.AddRandomGroup("Chiito_EN", "Misnomer_EN", "Misnomer_EN");
            med.AddRandomGroup("Chiito_EN", "Misnomer_EN", "Pinano_EN");
            med.AddRandomGroup("Chiito_EN", "Bullet_EN", "MudLung_EN", "MudLung_EN");
            med.AddRandomGroup("Chiito_EN", "LockJaw_EN", "Waltz_EN", "Waltz_EN");
            med.AddRandomGroup("Chiito_EN", "Wavebreaker_EN", "Wall_EN", "Wall_EN");
            med.AddRandomGroup("Chiito_EN", "VoiceTrumpet_EN", "VoiceTrumpet_EN");
            med.AddRandomGroup("Chiito_EN", "Waltz_EN", "Waltz_EN", "Waltz_EN");
            med.AddRandomGroup("Chiito_EN", "Hauntling_EN", "MudLung_EN", "MudLung_EN");
            med.AddRandomGroup("Chiito_EN", "Papereater_EN", Jumble.Yellow, Jumble.Red);
            med.AddRandomGroup("Chiito_EN", "Papereater_EN", Jumble.Unstable, Jumble.Red);
            med.AddRandomGroup("Chiito_EN", "Jabberwocky_EN", "Wringle_EN");

            med = new AddTo(Shore.H.Zucchini.Med);
            med.AddRandomGroup(Enemies.Zucchini, "Chiito_EN", "LostSheep_EN");

            AddTo hard = new AddTo(Shore.H.Zucchini.Hard);
            hard.AddRandomGroup(Enemies.Zucchini, "Chiito_EN", Enemies.Mungling);

            med = new AddTo(Shore.H.Satellite.Med);
            med.AddRandomGroup("Satellite_EN", "Chiito_EN", "Arceles_EN");

            hard = new AddTo(Shore.H.Satellite.Hard);
            hard.AddRandomGroup("Satellite_EN", "Chiito_EN", "LittleBeak_EN");

            hard = new AddTo(Shore.H.Comber.Hard);
            hard.AddRandomGroup("Beachcomber_EN", "Chiito_EN");
            hard.AddRandomGroup("Beachcomber_EN", "Chiito_EN", "LostSheep_EN");

            med = new AddTo(Shore.H.Penguin.Med);
            med.AddRandomGroup(Enemies.Penguin, "Chiito_EN", "Wringle_EN");

            hard = new AddTo(Shore.H.Penguin.Hard);
            hard.AddRandomGroup(Enemies.Penguin, "Chiito_EN", "VoiceTrumpet_EN", "VoiceTrumpet_EN");

            hard = new AddTo(Shore.H.Clown.Hard);
            hard.AddRandomGroup("Clown_EN", "Chiito_EN");

            hard = new AddTo(Shore.H.Amalga.Hard);
            hard.AddRandomGroup("33_EN", "Wall_EN", "Wall_EN", "Chiito_EN");
            hard.AddRandomGroup("33_EN", "Chiito_EN", "Chiito_EN", "Skyloft_EN");
        }
    }
}
