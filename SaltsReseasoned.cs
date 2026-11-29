using BepInEx;
using BrutalAPI;
using System;
using System.Reflection;
using UnityEngine;
using SaltEnemies_Reseasoned;
using SaltsEnemies_Reseasoned.Chapter1.LostSheep;

namespace SaltsEnemies_Reseasoned
{

    [BepInPlugin("000.saltenemies", "Salt Enemies (TM) Reseasoned", "1.1.7.8")]//next is 1.1.7.8
    [BepInDependency("BrutalOrchestra.BrutalAPI", BepInDependency.DependencyFlags.HardDependency)]
    public class SaltsReseasoned : BaseUnityPlugin
    {
        public static int trolling = UnityEngine.Random.Range(0, 100);
        public static int silly = UnityEngine.Random.Range(0, 100);
        public static int rando => UnityEngine.Random.Range(0, 100);

        public static AssetBundle saltsAssetBundle;
        public static AssetBundle Group4;
        public static AssetBundle Meow;
        public static AssetBundle Dreams;

        public static SaltsReseasoned Self;

        //change this to false when pushing public version
        public static bool DebugVer = false;
        //change this to false when pushing public version
        public static bool Testing = false;

        public void Awake()
        {
            Self = this;

            Logger.LogInfo("they salt on my enemies till i season?");

            saltsAssetBundle = AssetBundle.LoadFromMemory(ResourceLoader.ResourceBinary("hawthorne"));
            Group4 = AssetBundle.LoadFromMemory(ResourceLoader.ResourceBinary("group4"));
            Meow = AssetBundle.LoadFromMemory(ResourceLoader.ResourceBinary("meowy"));
            Dreams = AssetBundle.LoadFromMemory(ResourceLoader.ResourceBinary("dreams"));

            //Setup
            #region Setup
            //PCall(ResourceLoaderHook.Setup);
            CustomVisuals.Setup();
            FleetingValue.Setup();
            AnglerHandler.Setup();
            AttackSlotsErrorHook.Setup();
            MainMenuException.Setup();
            NotificationHook.Setup();
            CrowIntents.Add();
            EnemyRefresher.Setup();
            CameraEffects.Setup();
            ModCamera.Setup();
            SaltPassivesCamera.Setup();
            PostLoading.Setup();
            ShinyHandler.Setup();
            HooksGeneral.Setup();
            PCall(FallColor.Setup);
            PCall(GibsFix.Setup);
            PCall(ShuaHandler.Setup);
            StarlessPassiveAbility.Setup();
            TurnStarter.Setup();
            GlassedSunHandler.Setup();
            PCall(AuthorHandler.Setup);
            //PCall(ShieldPiercer.Setup);
            PCall(Debugger.Setup);
            PCall(DeterminedHandler.Setup);
            PCall(StarlessEncounterHandler.Setup);
            PCall(Chocolate.Hook);
            PCall(FeatherGunCondition.AddTypes);
            PCall(GlowingHatManager.Setup);
            PCall(Tracker.Setup);
            //PCall(EncounterExtensions.PrepareSortingOrders);
            //PCall(EncounterExtensions.IncreaseGardenPortalOrder);
            PCall(CascadingDamageItemHandler.Setup);
            PCall(FirstPerTurnHandler.Setup);
            PCall(AllyTriggersHandler.Setup);
            PCall(PierceShieldHandler.Setup);
            PCall(FireNoReduce.Setup);
            PCall(KillCommand.Add);
            PCall(BlueSkyUnlockExtensions.Setup);
            PCall(ActuallyBlocksConstrictingHandler.Setup);
            PCall(DelayedAttackVisualizer.Add);
            PCall(Gatekeeper.Setup);
            PCall(LunopticonHandler.Setup);
            PCall(Research.Setup);
            PCall(TransformerEnemyHandler.Setup);
            PCall(ExtendOrphFloor.Perform);
            PCall(GeneralConfig.Setup);
            PCall(ToysPool.Add);
            PCall(SupportsGlitchConfigEr.Setup);
            PCall(EcstasyPool.Setup);
            PCall(RemovesPure.Spoggles);
            #endregion

            //Add To Glossary
            #region Adding to Glossary
            LoadedDBsHandler.StatusFieldDB.TryGetStatusEffect("Stunned_ID", out StatusEffect_SO Stunned);
            if (!LoadedDBsHandler.GlossaryDB._StatusInfos.Contains(Stunned.EffectInfo))
            {
                LoadedDBsHandler.GlossaryDB.AddNewStatusID(Stunned.EffectInfo);
            }
            #endregion

            //Statuses
            Anesthetics.Add();
            Inverted.Add();
            Left.Add();
            Pale.Add();
            Power.Add();
            Determined.Add();
            DivineSacrifice.Add();
            PCall(Inspiration.Add);
            Favor.Add();
            Muted.Add();
            Roots.Add();
            Photo.Add();
            Dodge.Add();
            Entropy.Add();
            Haste.Add();
            //Hollow.Add();
            Acid.Add();
            PCall(Terror.Add);
            Drowning.Add();
            Water.Add();
            PCall(Slip.Add);
            PCall(Mold.Add);
            Pimples.Add();
            PCall(Green.Add);
            PCall(Red.Add);
            PCall(Blue.Add);
            PCall(Magnetism.Add);
            PCall(Looming.Add);

            //CH1 Enemies
            LostSheep.Add();
            Enigma.Add();
            DeadPixel.Add();
            LittleAngel.Add();
            DeadGod.Add();

            //CH2 Enemies
            ManFish.Add();
            Satyr.Add();
            Denial.Add();
            Derogatory.Add();
            PCall(Derogatory.Invoked);
            Something.Add();

            //CH3 Enemies
            AFlower.Add();
            StarGazer.Add();
            Freud.Add();
            Crow.Add();

            //CH4 Enemies
            MechanicalLens.Add(); //ADD MOD EFFECTS
            RusticJumbleGuts.Add();
            MortalSpoggle.Add();
            CoinHunter.Add();

            //CH6 Enemies
            Delusion.Add();
            FakeAngel.Add();
            RBYPFlowers.Add();

            //CH7 Enemies
            PCall(Deep.Add);
            PCall(War.Add);
            PCall(Postmodern.Add);

            //CH8 Enemies
            Solvent.Add();
            WindSong.Add();
            Sigil.Add();
            SemiRealisticTank.Add();
            TheEndOfTime.Add();

            //CH9 enemies
            PCall(Grandfather.Add);
            PCall(Butterfly.Add);
            PCall(StalwartTortoise.Add);
            PCall(GreyFlower.Add);

            //CH10 Enemies
            PCall(MiniReaper.Add);
            Medamaude.Add();
            PCall(Miriam.Add);
            PCall(Shua.Add);
            PCall(Merced.Add);
            PCall(Skyloft.Add);

            //CH11 Enemies
            PCall(GlassFigurine.Add);
            PCall(Tripod.Add);
            PCall(Rabies.Add);
            PCall(Nameless.Add);
            PCall(Damocles.Add);
            PCall(Kyotlokutla.Add);

            //CH12 Enemies
            PCall(LittleBeak.Add);
            PCall(Hunter.Add);
            PCall(Firebird.Add);
            PCall(Warbird.Add);

            //CH13 Enemies
            PCall(BlackStar.Add);
            PCall(Singularity.Add);
            PCall(Windle.Add);
            PCall(Indicator.Add);
            PCall(Maw.Add);
            PCall(Visual.Add);

            //CH14 Enemies
            PCall(AbyssAngel.Add);
            PCall(YNL.Add);
            PCall(Arceles.Add);
            PCall(MidnightTrafficLight.Add);
            PCall(Pinano.Add);
            PCall(Minana.Add);
            PCall(Children.Add);

            //CH15 Enemies
            PCall(YellowBot.Add);
            PCall(RedBot.Add);
            PCall(BlueBot.Add);
            PCall(PurpleBot.Add);
            PCall(GreyBot.Add);
            PCall(GlassedSun.Add);

            //CH16 Enemies
            PCall(Crystal.Add);
            PCall(Candy.Add);
            PCall(Dragon.Add);
            PCall(OdeToHumanity.Add);
            PCall(TortureMeNot.Add);

            //CH17 Enemies
            PCall(Ufo.Add);
            PCall(YellowAngel.Add);
            PCall(NobodyGrave.Add);
            PCall(Defender.Add);
            PCall(Evileye.Add);
            PCall(EvilDog.Add);

            //CH18 Enemies
            PCall(Shooter.Add);
            PCall(SkeletonHead.Add);
            PCall(Sinker.Add);
            PCall(Dangler.Add);
            PCall(PersonalAngel.Add);
            PCall(Complimentary.Add);

            //CH19 Enemies
            PCall(Wednesday.Add);
            PCall(Starless.Add);
            PCall(Eyeless.Add);
            PCall(Yang.Add);
            PCall(Yin.Add);
            PCall(Pawn.Add);

            //CH20 Enemies
            PCall(TwoThousandNine.Add);
            PCall(Chiito.Add);
            PCall(Solitaire.Add);
            PCall(Foxtrot.Add);

            //CH21 Enemies
            PCall(Author.Add);
            PCall(Monster.Add);
            PCall(Wall.Add);
            PCall(Amalga.Add);
            PCall(DeadOrAlive.Add);
            PCall(Waltz.Add);
            PCall(Trumpet.Add);

            //CH22 Enemies
            PCall(Hauntling.Add);
            PCall(Insider.Add);
            PCall(CorpseChan.Add);
            PCall(Untitled.Add);
            PCall(Jabberwocky.Add);
            PCall(InTheDark.Add);
            PCall(Sundowner.Add);

            //CH23 Enemies
            PCall(ImaginaryDemon.Add);
            PCall(RYBPEcstasy.Add);
            PCall(WolfColony.Add);
            PCall(WolfLarvae.Add);
            PCall(Stalker.Add);

            //CH24 Enemies
            PCall(Lunoscope.Add);
            PCall(Panopticon.Add);
            PCall(Nume.Add);
            PCall(Papereater.Add);
            PCall(Whale.Add);
            PCall(Ecstasy99.Add);

            //CH25 Enemies
            PCall(AbandonedPuppet.Add);
            PCall(HandOfGod.Add);
            PCall(Nine.Add);
            PCall(Mimita.Add);
            PCall(MechanicalAngel.Add);

            //CH26 Enemies
            PCall(Eclipse.Add);
            PCall(ILoveYou.Add);
            PCall(Celebration.Add);
            PCall(Lightbulbkin.Add);
            PCall(Melder.Add);
            PCall(Vivarium.Add);

            //CH27 Enemies
            PCall(SevenSins.Add);
            PCall(NeverMind.Add);
            PCall(Trollers.Add);
            PCall(Slave.Add);

            //BOSSES
            //shore
            PCall(Smilers.Add);
            PCall(BlackAndBlue.Add);
            PCall(CrowChild.Add);

            //orph
            PCall(Tv.Add);
            PCall(Invention.Add);

            //garden
            PCall(BlueSky.Add);

            //CH1 Encounters
            LostSheepEncounters.Add();
            EnigmaEncounters.Add();
            DeadPixelEncounters.Add();
            LittleAngelEncounters.Add();
            DeadGodEncounter.Add();

            //CH2 Encounters
            ManFishEncounters.Add();
            SatyrEncounters.Add();
            SomethingEncounters.Add();

            //CH3 Encounters
            AFlowerEncounters.Add();
            StarGazerEncounters.Add();
            FreudEncounters.Add();
            CrowEncounters.Add();

            //CH4 Encounters
            MechanicalLensEncounters.Add();
            MortalSpoggleEncounters.Add();
            RusticJumbleGutsEncounter.Add();
            PCall(ShinyEncounters.Add);

            //CH6 Encounters
            DelusionEncounters.Add();
            BlueFlowerEncounters.Add();
            RedFlowerEncounters.Add();
            YellowFlowerEncounters.Add();
            PurpleFlowerEncounters.Add();

            //CH7 Encounters
            TheDeepEncounter.Add();
            //PCall(PostmodernEncounter.Add);

            //CH8 Encounters
            SigilEncounters.Add();
            TheEndOfTimeEncounters.Add();
            SemiRealisticTankEncounters.Add();
            SolventEncounters.Add();
            WindSongEncounters.Add();

            //CH9 Encounters
            PCall(GrandfatherEncounters.Add);
            PCall(GreyFlowerEncounters.Add);
            PCall(StalwartTortoiseEncounters.Add);
            PCall(SpectreWitchFamiliarEncounters.Add);

            //CH10 Encounters
            PCall(MiniReaperEncounters.Add);
            PCall(MedamaudeEncounters.Add);
            PCall(MercedEncounters.Add);
            PCall(SkyloftEncounters.Add);
            PCall(MiriamEncounters.Add);
            PCall(ShuaEncounters.Add);

            //CH11 Encounters
            PCall(TripodEncounters.Add);
            PCall(GlassFigurineEncounters.Add);
            PCall(RabiesEncounters.Add);
            PCall(KyotlokutlaEncounters.Add);
            PCall(DamoclesEncounters.Add);
            PCall(NamelessEncounters.Add);

            //CH12 Encounters
            PCall(LittleBeakEncounters.Add);
            PCall(HunterEncounters.Add);
            PCall(FirebirdEncounters.Add);
            PCall(WarbirdEncounters.Add);

            //CH13 Encounters
            PCall(WindleEncounters.Add);
            PCall(BlackStarEncounters.Add);
            PCall(IndicatorEncounters.Add);
            PCall(MawEncounters.Add);

            //CH14 Encounters
            PCall(AbyssAngelEncounters.Add);
            PCall(YourNewLifeEncounters.Add);
            PCall(MidnightTrafficLightEncounters.Add);
            PCall(ArcelesEncounters.Add);
            PCall(MinanaEncounters.Add);
            PCall(PinanoEncounters.Add);
            PCall(ChildrenEncounters.Add);

            //CH15 Encounters
            PCall(RedBotEncounters.Add);
            PCall(YellowBotEncounters.Add);
            PCall(BlueBotEncounters.Add);
            PCall(PurpleBotEncounters.Add);
            PCall(GreyBotEncounters.Add);
            PCall(GlassedSunEncounters.Add);

            //CH16 Encounters
            PCall(CrystallineCorpseEaterEncounters.Add);
            PCall(TortureMeNotEncounters.Add);
            PCall(DragonEncounters.Add);
            PCall(OdeToHumanityEncounters.Add);

            //CH17 Encounters
            PCall(NobodyGraveEncounters.Add);
            PCall(ToyUfoEncounters.Add);
            PCall(EvileyeEncounters.Add);
            PCall(YellowAngelEncounters.Add);
            PCall(ChienTindalouEncounters.Add);

            //CH18 Encounters
            PCall(SinkerEncounters.Add);
            PCall(SkeletonShooterEncounters.Add);
            PCall(ComplimentaryEncounters.Add);
            PCall(PersonalAngelEncounters.Add);

            //CH19 Encounters
            PCall(WednesdayEncounters.Add);
            PCall(StarlessEncounters.Add);
            PCall(PawnAEncounters.Add);
            PCall(YangEncounters.Add);
            PCall(YinEncounters.Add);

            //CH20 Encounters
            PCall(TwoThousandNineEncounters.Add);
            PCall(ChiitoEncounters.Add);
            PCall(SolitaireEncounters.Add);
            PCall(FoxtrotEncounters.Add);

            //CH21 Encounters
            PCall(AuthorEncounters.Add);
            PCall(WallEncounters.Add);
            PCall(AmalgaEncounters.Add);
            PCall(DeadOrAliveEncounters.Add);
            PCall(WaltzEncounters.Add);
            PCall(VoiceTrumpetEncounters.Add);

            //CH22 Encounters
            PCall(HauntlingEncounters.Add);
            PCall(InsiderEncounters.Add);
            PCall(CorpseChanEncounters.Add);
            PCall(UntitledEncounter.Add);
            PCall(JabberwockyEncounters.Add);
            PCall(InTheDarkEncounters.Add);
            PCall(SundownerEncounters.Add);

            //CH23 Encounters

            //CH24 Encounters
            PCall(LunoscopeEncounters.Add);
            PCall(PanopticonEncounters.Add);
            PCall(NumeEncounters.Add);
            PCall(PapereaterEncounters.Add);
            PCall(WhaleEncounters.Add);
            PCall(Ecstasy99Encounters.Add);

            //CH25 Encounters

            //CH26 Encounters
            PCall(EclipseEncounters.Add);
            PCall(ILoveYouEncounters.Add);
            PCall(CelebrationEncounters.Add);
            PCall(LightbulbkinEncounters.Add);
            PCall(MelderEncounters.Add);
            PCall(VivariumEncounters.Add);

            //CH27 Encounters
            PCall(NeverMindEncounters.Add);
            PCall(TrollerEncounters.Add);
            PCall(SlaveEncounters.Add);

            //BOSSES
            //shore
            PCall(SmilerEncounter.Add);
            PCall(BlackAndBlueEncounters.Add);
            PCall(CrowChildEncounter.Add);

            //orph
            PCall(TvEncounter.Add);
            PCall(InventionEncounter.Add);

            //garden
            PCall(BlueSkyEncounters.Add);

            PCall(DeathQuotes.Add);

            //items
            PCall(ItemsFirst.Add);
            PCall(Achievements.AddBosses);
            PCall(Achievements.AddChapters);

            PCall(Defacer.Add);

            //moving the passives glossary here.
            
            //CH1
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Freakout.png"), "Freak Out", "Upon receiving any damage, apply 0-1 Power to all allies.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Anesthetics.png"), "Numb", "Apply a certain amount of Anesthetics to this enemy at the start of each turn.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Jumpy.png"), "Jumpy", "Upon being damaged, move to a random position. Upon performing an ability, move to a random position.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Lightweight.png"), "Lightweight", "Upon moving, 50% chance to move Left or Right.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Unmasking.png"), "Unmasking", "Upon taking a certain amount of direct damage or higher, remove Confusion and Obscured as passives from this unit.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Desperate.png"), "Desperate", "On being directly damaged, gain a certain amount of Determined.");

            //CH2
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Fishing.png"), "Fishing", "Upon taking direct damage, spawn a \"Fish.\" The weight of the fish spawned increases upon taking more damage.");
            
            //CH3
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("DontTouchMe.png"), "Don't Touch Me", "Upon being clicked, gain an additional action on the timeline.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("StarPassive.png"), "Illusory", "This unit is immune to both direct and indirect damage.");
            
            //CH4
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Revenge.png"), "Revenge", "On taking direct damage, give this unit another action.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ApostlePassive.png"), "Apostle", "On any other enemy being directly damaged, prematurely perform this enemy's next action on the timeline.");
            //AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("PickPocket.png"), "Pick-Pocket", "On Fleeing, steal a certain amount of coins.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("DivineSacrifice.png"), "Substitute", "Permanently applies Divine Sacrifice to this unit.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("InspirationIcon.png"), "Inspired", "This unit is Inspired.");

            //CH6
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("SchizophrenicPassive.png"), "Neurotic", "Upon any party member manually moving, reroll one of this enemy's actions on the timeline.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("splatter.png"), "Splatter", "On death, produce a certain amount of Pigment of this unit's health color.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Overgrowth.png"), "Overgrowth", "On taking direct damage, grow Roots in the Opposing position.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("EscapistPassive.png"), "Escapist", "On using an ability, move to a random unoccupied position.");

            //CH7
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("saltwater.png"), "Salinity", "On receiving direct damage, produce a certain amount of Blue Pigment.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Joeverflow.png"), "Asphyxiation", "Overflow under a certain amount will not trigger.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("NoMenu.png"), "Locked In", "The pause menu can no longer be accessed.");

            //CH8
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("survival.png"), "Survival Instinct", "On death, deal a certain amount of damage to all Opponents.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("intimidated.png"), "Intimidated", "When an opponent moves in front of this enemy, reroll one of this unit's actions.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("CodaIcon.png"), "Coda", "On death, apply 3 Dodge, 3 Haste, and 3 Power to all allies.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("sigilPassive.png"), "Sigil", "At the start of each turn, reset this unit's Sigil.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("WarningPassive.png"), "Warning", "On receiving direct damage, increase all Negative Status and Field Effects on the Opposing targets.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("BacklashPassive.png"), "Backlash", "On taking direct damage, apply Shield to this unit's position for the amount of damage taken.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ParanoidSpeed.png"), "Acceleration", "If the opponent's portion of the turn takes longer than 60 seconds, inflict Entropy to all opponents.");

            //CH9
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Ethereal.png"), "Ethereal", "On taking any damage, instantly flee. When fleeing, this unit will return at the end of the timeline if combat hasn't ended.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Hemochromia.png"), "Heterochromia", "Upon receiving any kind of damage, randomize this unit's health colour.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("DisabledIcon.png"), "Disabled", "On receiving any damage over a certain amount, cancel one of this unit's actions.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("enrupture"), "Enruptured", "This unit is permanently Ruptured.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("UndonePassive.png"), "Undone", "On any party member or enemy receiving Pigment related damage, generate 1 Pigment of this unit's health color.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("heavily_armored"), "Heavily Armored", "If this unit's positions have no Shield, apply a certain amount of Shield there.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("algophobia"), "Algophobia", "Taking a certain amount of damage or more in one turn will make this unit instantly flee.");

            //CH10
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("MissFaced.png"), "Miss-Faced", "On being direct damaged and at the end of each round, this unit's health color changes between Red and Blue.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ScramblePassive.png"), "Scramble", "On any Infantile ally being directly damaged, randomly shuffle the positions of all allied units.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("WellPreservedPassive.png"), "Well-Preserved", "This unit is immune to indirect damage and damage from its allies.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Incomprehensible.png"), "Incomprehensible", "When an opponent moves in front of this unit, Mute them for a turn.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Dodge.png"), "Evasive", "Permenantly applies Dodge to this unit.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("Lazy.png"), "Lazy", "When fleeing, this enemy will return after a certain amount of rounds if combat hasn't ended.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("FlitheringIcon.png"), "Flithering", "On any ally dying, if there are no other allies without \"Withering\" or \"Flithering\" as passives, instantly flee.\nAt the start and end of this unit's portion of the turn, if there are no other allies without \"Cowardice\" or \"Flithering\" as passives, instantly flee.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("GraspingPassive.png"), "Grasping", "When a party member moves in front of this enemy, attempt to exhaust their movement.");

            //CH11
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("DamoclesPassive.png"), "Closure", "On receiving direct damage, there is a 50% chance that this unit instantly dies then deals the amount of damage taken to the Opposing unit.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("DisorientingPassive.png"), "Disorienting", "On taking direct damage, reroll the entire timeline.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("FractalPassive.png"), "Fractal", "At the end of the timeline, generate a certain amount of random pigment.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("HateYou.png"), "Vindictive", "This unit remembers its oppressors. On taking direct damage, inflict 1 Scar on the attacker.");

            //CH12
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("panic.png"), "Nervous", "On moving, gain another action.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("hunterpassive.png"), "Horrifying", "At the end of each round, if the Opposing unit has Terror deal a certain amount of damage to them.\nOn being directly damaged, Terrorize the Opposing unit.");
            //AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("CombativePassive.png"), "Combative", " This unit will flee after a set amount of turns.\nOn dealing or receiving damage, reset this unit's Fleeting counter.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("burningIcon.png"), "Burning", "On receiving direct damage, inflict a certain amount of Fire on this position and the Opposing position.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("rejuvination.png"), "Rejuvination", "On death, if this enemy is above a certain amount of maximum health, Resurrect it at half its maximum health.");

            //CH13
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("WindlePassive.png"), "Automated", "At the end of each turn, if this unit has not manually performed an ability, perform a random ability.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("CollapsePassive.png"), "Collapse", "On dying from Withering, spawn a specific unit.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("BlackstarPassive.png"), "Turbulent", "On being directly damaged, shuffle all enemy positions.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("IndicatorPassive.png"), "Compulsory", "On an Opponent moving in front of this unit, force the Opposing unit to perform a random ability.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("SpasmPassive.png"), "Spasm", "On death, all living allied units will attempt to prematurely perform their next turn then gain another action on the timeline if succesful.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("MawPassive.png"), "Bad Dog", "At the start of each round and on anything moving during the player's turn, if this enemy has an Opposing party member, remove all of its actions from the timeline. \nOtherwise, return all lost actions.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("SkinPeelingPassive.png"), "Skinning", "On being directly damaged, spawn as many of a specific enemy as possible.");

            //CH14
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("WavesPassive.png"), "Waves", "On moving, submerge the Opposing position in Deep Water.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("PracticalPassive.png"), "Practial", "On taking direct damage, shift one Light phase backwards.\nOn any ability being used other than by this unit, 50% chance to toggle the Crosswalk phase.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("WileyPassive.png"), "Whimsy", "Most Status Effects and some Field Effects will no longer decrease while this unit is in combat.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ViolentPassive.png"), "Violent", "On receiving direct damage, deal a certain amount of damage to the Opposing position.\nThis passive does not trigger if the damage was fatal.");

            //CH15
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("PillarPassive.png"), "Pillar", "On death, randomize the health color of all allies sharing this unit's health color.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("CCTVPassive.png"), "C.C.T.V.", "On any opponent manually moving or using an ability, move 1 space closer to them.");
            //AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("EradicatePassive.png"), "Eradicate", "At the end of the Player's turn, deal damage to the Opposing party member position.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("StainedPassive.png"), "Stained", "At the end of each round, transform into a random 'color enemy' of this unit's health color.");

            //CH16
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("SweetTooth.png"), "Sweet Tooth", "On dealing damage, gain an equivalent amount of Power.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ForgettingPassive.png"), "Forgetting", "On dying except from Withering, spawn a random 1-tile enemy from this area.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("AsleepDragonPassive.png"), "Slumber", "On taking any damage, awaken.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("RewritePassive.png"), "Rewrite", "On receiving direct damage, randomize the health colors of all party members and enemies.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("AutodidactPassive.png"), "Autodidact", "At the end of the Player's turn, reroll all of this enemy's abilities.");

            //CH17
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("KarmaPassive.png"), "Karma", "If this unit has a certain amount of health or less, it will perform an extra ability each turn.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("JitteryPassive.png"), "Jittery", "On any opponent manually moving, move to the Left or Right.");
            AddPassivesToGlossary.AddPassive(FlutteryCondition.Icon, "Fluttery", "On moving, move again in the same direction.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("CyclicalPassive.png"), "Cyclical", "This unit performs all of its abilities in numeric order.");
            AddPassivesToGlossary.AddPassive(WarpingHandler.Icon, "Warping", "Whenever anything damages this unit, move the attacker to the Left or Right.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("NylonPassive.png"), "Nylon", "On being directly damaged, spill Slip on the Opposing position.");

            //CH18
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("LonelyIcon.png"), "Lonely", "On any ally moving, dying, fleeing, or spawning, if this unit is not next to another ally attempt to move until it is next to one, unless there are no other allied units in combat.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("DivisibleIcon.png"), "Divisible", "On taking any damage, if there is available space split into 2 copies of this unit with half the health.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("PunisherPassive.png"), "Punisher", "On moving, a certain amount of Pale comes for the Opposing target. \nIf they already had over 100 Pale, it takes them.");

            //CH19
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("YinPassive.png"), "Dualism", "At the end of the timeline, transform this enemy.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("TraitorPassive.png"), "Traitor", "On receiving damage from an ally, deal a Painful amount of damage to the Opposing position.\nOn receiving damage from an opponent, deal a Little damage to the Left and Right allies.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("MelancholyPassive.png"), "Melancholy", "On taking direct damage, apply 1 Left on this unit and the Opposing position.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("GluttonyPassive.png"), "Gluttony", "On receiving direct damage, move Left and deal a Painful amount of damage to the Opposing position.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("AllSeeingPassive.png"), "All-Seeing", "On ending the round on the Rightmost tile, deal an Agonizing amount of damage to all opponents and transform into a specific unit.\n(If this unit starts combat on the rightmost tile, they will move Left 4 times.)");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("AllKnowingPassive.png"), "All-Knowing", "On moving to the Leftmost position, transform into a specific unit.\n(If this unit starts combat on the Leftmost tile, they will move Right 4 times.)");

            //CH20
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("RotaryPassive.png"), "Rotary", "On being damaged, move all the way to the Left or Right.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("StealthPassive.png"), "Stealth Mechanics", "At the start of combat, instantly flee.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("MarchingPassive.png"), "Marching", "On any ally without \"Marching\" as a passive moving, move Left or Right.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("FluidDynamicsPassive.png"), "Fluid Dynamics", "On death, spill Slip on the Opposing position.");

            //CH21
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ProphecyPassive.png"), "Prophecy", "On death, spawn a specific unit.\nIncrease the unit's health proportional to the amount of turns this unit has been in combat.\nTransfer all status effects from this unit to the spawned unit.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ScaryPassive.png"), "Scary", "On being directly damaged, Curse the Opposing unit.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("HidingPassive.png"), "Hiding", "On any opponent using an ability, move Left or Right.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("SeekingPassive.png"), "Seeking", "On using an ability, move in front of the closest opponent.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("MimicPassive.png"), "33", "On entering combat, gain Focus.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ProductionPassive.png"), "Production", "On any infantile enemy being damaged, spawn a specific enemy.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("AnnouncementPassive.png"), "Announcement", "Upon being removed from combat by any means, including dying or fleeing, inflict a slew of Negative Status Effects on the Opposing target.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("DivinerPassive.png"), "Diviner", "On being directly damaged, even if the damage was fatal, move to a random unoccupied position if possible.");

            //CH22
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("LovelyPassive.png"), "Lovely", "This enemy will use all of its abilities every round.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("HomunculusPassive.png"), "Homunculus", "At the end of the timeline, deal a certain amount of damage to the Opposing position.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ObserverPassive.png"), "Observer", "Whenever a unit moves in front of this unit, perform a certain ability.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("AltruisticPassive.png"), "Altruistic", "On being directly damaged, apply a certain amount of Determined to the Opposing unit.");

            //CH23
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("OverdosePassive.png"), "Overdose", "On being directly damaged, transform into a random other party member/enemy from a selection of party members/enemies.");

            //CH24
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("CausalityPassive.png"), "Causality", "On moving, deal a certain amount of damage to the current Opposing position at the start of the next turn.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ComissionerPassive.png"), "Commissioner", "On being directly damaged, force the Opposing party member to perform this enemy's first action.\nIf successful, remove that action and give this enemy another one.");

            //CH25
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ControlPassive.png"), "Control", "This enemy decides when it gets to move.");

            //CH26
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("PassiveFantastic.png"), "Fantastic", "On being directly damaged, gain a certain amount of Dodge.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("BoxPassive.png"), "Curio", "When the Player's mouse is not hovering over this enemy, it becomes more aggressive and will attempt to perform its next ability in the timeline.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("PawsomePassive.png"), "Pawsome", "On any party member manually moving, this enemy will change its health color from Red to Purple or vice versa.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("MeldedPassive.png"), "Melded", "On fleeing, halve the target unit's current health and inflict a slew of Negative Status Effects on them.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("NonomnumuburamumaPassive.png"), "Nonomnumuburamuma", "This enemy will perform 0 actions per turn by default.");

            //CH27
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("VivaciousPassive.png"), "Vivacious", "At the end of the round, move Left or Right.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("EmptinessPassive.png"), "Emptiness", "On being directly damaged, swap missing healths with the attacker.");


            //BOSSES
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("SunkPassive.png"), "Sunk", "All positions are in permenant Deep Water.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("RadicalPassive.png"), "Radical", "On being damaged, Adjust All Lights.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("SystemicPassive.png"), "Systemic", "When this enemy is damaged a certain amount of times, queue a specific ability.");
            AddPassivesToGlossary.AddPassive(ResourceLoader.LoadSprite("ActingPassive.png"), "Acting", "On being damaged, perform this enemy's next ability on the timeline and queue another one.");

            //EXTRA
            PCall(Tweak.Setup);

            //FUN
            PCall(TheMoon.AddMoon);
            PCall(TheMoon.AddStars);
            PCall(TheMoon.AddEncounters);

            Logger.LogInfo("Seasons greasons");
        }

        public static void PCall(Action call)
        {
            try { call(); }
            catch (Exception ex)
            {
                try
                {
                    Debug.LogError(call.GetMethodInfo().ReflectedType + " " + call.GetMethodInfo().Name + " FUCKING FAILED TO GET ADDED");
                }
                catch
                {
                    Debug.LogError("some fucking function failed to get added");
                }

                Debug.LogError(ex.ToString() + ex.Message + ex.StackTrace);
            }
        }
        public static void PCall(Action<int> call, int var)
        {
            try { call(var); }
            catch (Exception ex)
            {
                try
                {
                    Debug.LogError(call.GetMethodInfo().Name + " FUCKING FAILED TO GET ADDED");
                }
                catch
                {
                    Debug.LogError("some fucking function failed to get added");
                }

                Debug.LogError(ex.ToString() + ex.Message + ex.StackTrace);
            }
        }
    }
}
