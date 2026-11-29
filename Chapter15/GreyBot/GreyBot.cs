using BrutalAPI;
using SaltEnemies_Reseasoned;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SaltsEnemies_Reseasoned
{
    public static class GreyBot
    {
        public static void Add()
        {
            Enemy grey = new Enemy("Auditory Apparatus", "GreyBot_EN")
            {
                Health = 32,
                HealthColor = Pigments.Grey,
                CombatSprite = ResourceLoader.LoadSprite("GreyBotIcon.png"),
                OverworldAliveSprite = ResourceLoader.LoadSprite("GreyBotWorld.png", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("GreyBotDead.png", new Vector2(0.5f, 0f), 32),
                Priority = Priority.VeryFast,
                DamageSound = "event:/Hawthorne/Surround/GreyBotHit",
                DeathSound = "event:/Hawthorne/Surround/GreyBotDie",
            };
            grey.PrepareEnemyPrefab("assets/bot/GreyBot_Enemy.prefab", SaltsReseasoned.saltsAssetBundle, SaltsReseasoned.saltsAssetBundle.LoadAsset<GameObject>("assets/bot/GreyBot_Gibs.prefab").GetComponent<ParticleSystem>());
            grey.AddUnitType("Robot");

            //CCTV
            PerformEffectPassiveAbility cctv = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            cctv._passiveName = "C.C.T.V.";
            cctv.passiveIcon = ResourceLoader.LoadSprite("CCTVPassive.png");
            cctv.m_PassiveID = "CCTV_PA";
            cctv._enemyDescription = "On any party member manually moving or using an ability, move 1 space closer to them.";
            cctv._characterDescription = "On any enemy moving or using an ability, move 1 space closer to them.";
            cctv.conditions = ScriptableObject.CreateInstance<CCTVCondition>().SelfArray();
            cctv.doesPassiveTriggerInformationPanel = true;
            cctv._triggerOn = new TriggerCalls[] { CCTVHandler.Trigger, JitteryHandler.Call };
            cctv.effects = Effects.GenerateEffect(ScriptableObject.CreateInstance<MoveTowardsNearestEnemyEffect>(), 1, Slots.Self).SelfArray();

            ExtraAttackPassiveAbility baseExtra = LoadedAssetsHandler.GetEnemy("Xiphactinus_EN").passiveAbilities[1] as ExtraAttackPassiveAbility;
            ExtraAttackPassiveAbility cannon = ScriptableObject.Instantiate<ExtraAttackPassiveAbility>(baseExtra);
            cannon._passiveName = "Sound Cannon";
            cannon._enemyDescription = "This enemy will perforn the extra ability \"Sound Cannon\" each turn.";
            Ability bonus = new Ability("SoundCannon_A");
            bonus.Name = "Sound Cannon";
            bonus.Description = "Deal an Agonizing amount of damage to the Opposing party member.";
            bonus.Priority = Priority.VeryFast;
            bonus.Effects = new EffectInfo[1];
            bonus.Effects[0] = Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 7, Slots.Front);
            bonus.Visuals = CustomVisuals.GetVisuals("Salt/Cannon");
            bonus.AnimationTarget = Targeting.Slot_Front;
            bonus.AddIntentsToTarget(Targeting.Slot_Front, IntentType_GameIDs.Damage_7_10.ToString().SelfArray());
            AbilitySO ability = bonus.GenerateEnemyAbility(true).ability;
            cannon._extraAbility.ability = ability;

            PerformEffectPassiveAbility eradicate = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            eradicate.name = "Eradicate_Damage_7_PA";
            eradicate._passiveName = "Eradicate (7)";
            eradicate.m_PassiveID = "Eradicate_PA";
            eradicate.passiveIcon = ResourceLoader.LoadSprite("EradicatePassive.png");
            eradicate._characterDescription = "IDFK";
            eradicate._enemyDescription = "At the end of the Player's turn, deal an Agonizing amount of damage to the Opposing party member position.";
            eradicate.doesPassiveTriggerInformationPanel = true;
            eradicate._triggerOn = [TriggerCalls.OnPlayerTurnEnd_ForEnemy];
            eradicate.conditions = [];
            eradicate.effects = [
                Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/Cannon", false, Slots.Front)),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 7, Slots.Front),
                ];

            grey.AddPassives(new BasePassiveAbilitySO[] { cctv, BotGeneral.Pillar });

            IsFrontTargetCondition hasFront = ScriptableObject.CreateInstance<IsFrontTargetCondition>();
            hasFront.returnTrue = true;
            DamageEffect damage = ScriptableObject.CreateInstance<DamageEffect>();

            Ability huntsman = new Ability("Huntsman", "Huntsman_A");
            huntsman.Description = "\nDeal an Agonizing amount of damage to the Opposing party member.\nMove 1 space towards the closest party member. If there is an Opposing party member, inflict 1 Constricted on their position.";
            huntsman.Rarity = Rarity.Common;
            huntsman.Effects = new EffectInfo[3];
            huntsman.Effects[0] = Effects.GenerateEffect(damage, 7, Slots.Front);
            huntsman.Effects[1] = Effects.GenerateEffect(ScriptableObject.CreateInstance<MoveTowardsNearestEnemyEffect>(), 1, Slots.Self);
            huntsman.Effects[2] = Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyConstrictedSlotEffect>(), 1, Slots.Front, hasFront);
            huntsman.AddIntentsToTarget(Slots.Front, ["Damage_7_10"]);
            huntsman.AddIntentsToTarget(Slots.Self, IntentType_GameIDs.Swap_Sides.ToString().SelfArray());
            huntsman.AddIntentsToTarget(Slots.Front, IntentType_GameIDs.Field_Constricted.ToString().SelfArray());
            huntsman.Visuals = CustomVisuals.GetVisuals("Salt/Reload");
            huntsman.AnimationTarget = Slots.Front;

            Ability rush = new Ability("Blind Rush", "BlindRush_A");
            rush.Description = "Deal an Agonizing amount of damage to the Opposing party member.\nMove all the way to the Left or to the Right.";
            rush.Rarity = Rarity.Common;
            rush.Effects = [
                Effects.GenerateEffect(damage, 7, Slots.Front),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<MoveAllTheWayOneSideEffect>(), 1, Slots.Self)
                ];
            rush.AddIntentsToTarget(Slots.Front, ["Damage_7_10"]);
            rush.AddIntentsToTarget(Slots.Self, IntentType_GameIDs.Swap_Mass.ToString().SelfArray());
            rush.Visuals = CustomVisuals.GetVisuals("Salt/Class");
            rush.AnimationTarget = Slots.Front;

            //SweepersHandler.Setup();
            Ability sweepers = new Ability("Sweepers", "CCTV_Sweepers_A");
            sweepers.Description = "Move Left or Right, then deal an Agonizing amount of damage to the Opposing party member.";
            sweepers.Rarity = Rarity.Uncommon;
            sweepers.Effects = new EffectInfo[3];
            sweepers.Effects[0] = Effects.GenerateEffect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, Slots.Self);
            sweepers.Effects[1] = Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/Gunshot", false, Slots.Front));
            sweepers.Effects[2] = Effects.GenerateEffect(damage, 7, Slots.Front);
            //sweepers.AddIntentsToTarget(Slots.Front, IntentType_GameIDs.Damage_1_2.ToString().SelfArray());
            sweepers.AddIntentsToTarget(Slots.Self, IntentType_GameIDs.Swap_Sides.ToString().SelfArray());
            sweepers.AddIntentsToTarget(Slots.Front, ["Damage_7_10"]);
            // sweepers.Visuals = CustomVisuals.GetVisuals("Salt/Gunshot");
            sweepers.Visuals = null;
            sweepers.AnimationTarget = Slots.Front;


            //construct that works on enemies
            RandomAbilityPassive construct = ScriptableObject.CreateInstance<RandomAbilityPassive>();
            construct._passiveName = LoadedAssetsHandler.GetCharacter("Doll_CH").passiveAbilities[0]._passiveName;
            construct.passiveIcon = LoadedAssetsHandler.GetCharacter("Doll_CH").passiveAbilities[0].passiveIcon;
            construct.m_PassiveID = LoadedAssetsHandler.GetCharacter("Doll_CH").passiveAbilities[0].m_PassiveID;
            construct._enemyDescription = LoadedAssetsHandler.GetCharacter("Doll_CH").passiveAbilities[0]._enemyDescription;
            construct._characterDescription = LoadedAssetsHandler.GetCharacter("Doll_CH").passiveAbilities[0]._characterDescription;
            construct._triggerOn = new TriggerCalls[]
            {
                (TriggerCalls) 889532//old zensuke trigger
            };
            AddPassiveWithDisplayEffect gain = ScriptableObject.CreateInstance<AddPassiveWithDisplayEffect>();
            gain.passive = construct;
            RemovePassiveWithDisplayEffect lose = ScriptableObject.CreateInstance<RemovePassiveWithDisplayEffect>();
            lose.passive = construct;

            RerollTargetConstructEffect reroll = ScriptableObject.CreateInstance<RerollTargetConstructEffect>();

            ApplyPimplesEffect rando = ScriptableObject.CreateInstance<ApplyPimplesEffect>();
            rando._RandomBetweenPrevious = true;

            RemoveTargetSpecifiedAbilitiesEffect pop_post = ScriptableObject.CreateInstance<RemoveTargetSpecifiedAbilitiesEffect>();
            pop_post.ability = "Bot_PostPostular_A";
            pop_post.ShowPopup = false;
            //Rarity.CreateAndAddCustomRarityToPool("bot3", 3);

            Ability postular = new Ability("Bot_PostPostular_A")
            {
                Name = "Post-Postular",
                Description = "Gain 10 Shield.\nLose this ability and Gain \"Construct\" as a passive.",
                Rarity = Rarity.GetCustomRarity("rarity5"),
                Priority = Priority.Slow,
                Effects = new EffectInfo[]
                {
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 10, Slots.Self),
                            Effects.GenerateEffect(pop_post, 1, Slots.Self),
                            Effects.GenerateEffect(reroll, 1, Slots.Self),
                            Effects.GenerateEffect(gain, 1, Slots.Self),
                },
                Visuals = CustomVisuals.GetVisuals("Salt/Pop"),
                AnimationTarget = TargettingBySameHealthColor.Create(true, false),
            };
            postular.AddIntentsToTarget(Slots.Self, ["Field_Shield", IntentType_GameIDs.PA_Construct.ToString()]);

            //ADD ENEMY
            grey.AddEnemyAbilities(new EnemyAbilityInfo[]
            {
                huntsman.GenerateEnemyAbility(true),
                rush.GenerateEnemyAbility(true),
                sweepers.GenerateEnemyAbility(true),
                postular.GenerateEnemyAbility(),
            });
            grey.AddEnemy(true, true);
            grey.enemy.AddToSynodPool();
            grey.enemy.AddToEcstasyPool();
        }
    }
}
