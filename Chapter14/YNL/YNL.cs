using BrutalAPI;
using SaltEnemies_Reseasoned;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

namespace SaltsEnemies_Reseasoned
{
    public static class YNL
    {
        public static void Add()
        {
            Enemy lobotomy = new Enemy("Your New Life!", "YNL_EN")
            {
                Health = 35,
                HealthColor = Pigments.Grey,
                CombatSprite = ResourceLoader.LoadSprite("LobotomyIcon.png"),
                OverworldAliveSprite = ResourceLoader.LoadSprite("LobotomyWorld.png", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("LobotomyDead.png", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/Hawthorne/Soisenay/YNLHit",
                DeathSound = "event:/Hawthorne/Soisenay/YNLDie",
                AbilitySelector = ScriptableObject.CreateInstance<AbilitySelector_YNL>()
            };
            lobotomy.PrepareMultiEnemyPrefab("assets/Lobotomy/Lobotomy_Enemy.prefab", SaltsReseasoned.saltsAssetBundle, SaltsReseasoned.saltsAssetBundle.LoadAsset<GameObject>("assets/Lobotomy/Lobotomy_Gibs.prefab").GetComponent<ParticleSystem>());
            (lobotomy.enemy.enemyTemplate as MultiSpriteEnemyLayout).OtherRenderers = new SpriteRenderer[]
            {
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (1)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (2)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (3)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (4)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (5)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (6)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (7)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (8)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (9)").GetComponent<SpriteRenderer>(),
                lobotomy.enemy.enemyTemplate.m_Data.m_Locator.transform.Find("Sprite").Find("Sprite (10)").GetComponent<SpriteRenderer>(),
            };
            lobotomy.AddUnitType("Robot");

            //APPOINTMENT
            ExtraAttackPassiveAbility baseExtra = LoadedAssetsHandler.GetEnemy("Xiphactinus_EN").passiveAbilities[1] as ExtraAttackPassiveAbility;
            DoubleExtraAttackPassiveAbility point = ScriptableObject.CreateInstance<DoubleExtraAttackPassiveAbility>();
            point.conditions = baseExtra.conditions;
            point.passiveIcon = baseExtra.passiveIcon;
            point.specialStoredData = baseExtra.specialStoredData;
            point.doesPassiveTriggerInformationPanel = baseExtra.doesPassiveTriggerInformationPanel;
            point.m_PassiveID = baseExtra.m_PassiveID;
            point._extraAbility = new ExtraAbilityInfo();
            point._extraAbility.rarity = baseExtra._extraAbility.rarity;
            point._extraAbility.cost = baseExtra._extraAbility.cost;
            point._secondExtraAbility = new ExtraAbilityInfo();
            point._secondExtraAbility.rarity = point._extraAbility.rarity;
            point._secondExtraAbility.cost = point._extraAbility.cost;
            point._passiveName = "Appointment";
            point._enemyDescription = "This enemy will perforn an extra ability \"Appointment\" each turn.";
            point._characterDescription = baseExtra._characterDescription;
            point._triggerOn = baseExtra._triggerOn;

            Ability bonus = new Ability("Appointment_A");
            bonus.Name = "Appointment";
            bonus.Description = "If there is no Opposing party member, queue \"Procedure\" as an additional action next turn.";
            bonus.Rarity = Rarity.Impossible;
            bonus.Effects = new EffectInfo[3];
            bonus.Effects[0] = Effects.GenerateEffect(ScriptableObject.CreateInstance<IsUnitEffect>(), 1, Slots.Front);
            bonus.Effects[1] = Effects.GenerateEffect(BasicEffects.GetVisuals("Weep_A", false, Slots.Self), 1, Slots.Front, BasicEffects.DidThat(false));
            bonus.Effects[2] = Effects.GenerateEffect(BasicEffects.SetStoreValue(DoubleExtraAttackPassiveAbility.value), 1, Slots.Self, BasicEffects.DidThat(false, 2));
            bonus.AddIntentsToTarget(Slots.Front, [IntentType_GameIDs.Misc_Hidden.ToString()]);
            bonus.AddIntentsToTarget(Slots.Self, [IntentType_GameIDs.Misc_Additional.ToString()]);
            bonus.Visuals = null;
            bonus.AnimationTarget = Slots.Front;
            point._extraAbility.ability = bonus.GenerateEnemyAbility(true).ability;

            Ability bins = new Ability("YNL_Procedure_A");
            bins.Name = "Procedure";
            bins.Description = "Move to the Left or Right. Deal an Agonizing amount of damage to the Opposing party member and remove all Passives from them.";
            bins.Effects = new EffectInfo[]
            {
                Effects.GenerateEffect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, Slots.Self),
                Effects.GenerateEffect(BasicEffects.GetVisuals("Absolve_1_A", true, Slots.Front)),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 7, Slots.Front),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<TargetAllPassivesRemovedRemovedEffect>(), 1, Slots.Front)
            };
            bins.AddIntentsToTarget(Slots.Self, [IntentType_GameIDs.Swap_Sides.ToString()]);
            bins.AddIntentsToTarget(Slots.Front, [IntentType_GameIDs.Damage_7_10.ToString(), "Misc"]);
            bins.Visuals = null;
            bins.AnimationTarget = Slots.Self;
            bins.Priority = Priority.Slow;
            point._secondExtraAbility.ability = bins.GenerateEnemyAbility(true).ability;

            PerformEffectPassiveAbility eradicate = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            eradicate.name = "Eradicate_Procedure_PA";
            eradicate._passiveName = "Procedure";
            eradicate.m_PassiveID = "Eradicate_PA";
            eradicate.passiveIcon = ResourceLoader.LoadSprite("EradicatePassive.png");
            eradicate._characterDescription = "IDFK";
            eradicate._enemyDescription = "At the end of the Player's turn, if there is no Opposing party member queue the ability \"Procedure.\"";
            eradicate.doesPassiveTriggerInformationPanel = true;
            eradicate._triggerOn = [TriggerCalls.OnPlayerTurnEnd_ForEnemy];
            eradicate.conditions = [ScriptableObject.CreateInstance<FrontDoesntExistEffectorCondition>()];
            eradicate.effects = [
                Effects.GenerateEffect(BasicEffects.GetVisuals("Weep_A", false, Slots.Front), 0, null),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<QueueProcedureEffect>(), 1, Slots.Self),
                ];

            lobotomy.AddPassives(new BasePassiveAbilitySO[] { eradicate, Passives.Constricting });

            //shocks
            Ability shock = new Ability("ShockTherapy_A")
            {
                Name = "Shock Therapy",
                Description = "Temporarily transform the Opposing party member into a random party member. \nIf the Opposing party member has already been transformed by this ability, lower their level.\nWhen attempting to lower a party member's level below 1, instantly kill them.",
                Rarity = Rarity.Common,
                Effects = new EffectInfo[]
                {
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<ShockTherapyEffect>(), 3, Slots.Front),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<LobotomySongEffect>(), 0, Slots.Front, BasicEffects.DidThat(true)),
                },
                Visuals = CustomVisuals.GetVisuals("Salt/Zap"),
                AnimationTarget = Slots.Front,
            };
            shock.AddIntentsToTarget(Slots.Front, [IntentType_GameIDs.Misc_Hidden.ToString(), "Damage_Death"]);

            //illuminate
            Ability illuminate = new Ability("Illuminate")
            {
                Name = "Illuminate",
                Description = "Remove all Status Effects from the Opposing party member. If no Status Effects were removed, Magnetize them and deal a Painful amount of damage to them.",
                Rarity = Rarity.Common,
                Effects = new EffectInfo[]
                {
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsByAmountEffect>(), 3, Slots.Front),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 3, Slots.Front, BasicEffects.DidThat(false)),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyMagnetismEffect>(), 5, Slots.Front, BasicEffects.DidThat(false, 2)),
                },
                Visuals = CustomVisuals.GetVisuals("Salt/Spotlight"),
                AnimationTarget = Slots.Front,
            };
            illuminate.AddIntentsToTarget(Slots.Front, [IntentType_GameIDs.Misc.ToString(), IntentType_GameIDs.Damage_3_6.ToString(), Magnetism.Intent]);

            //Replacement
            Ability Replace = new Ability("Replacement_A")
            {
                Name = "Replacement",
                Description = "Randomize the Opposing party member's ability costs and health color.\nAttempt to fill the pigment tray with random Pigment.",
                Rarity = Rarity.Common,
                Effects = new EffectInfo[]
                {
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<RandomizeCostsEffect>(), 1, Slots.Front),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<RandomizeTargetHealthColorEffect>(), 1, Slots.Front),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<GenerateFullBarManaEffect>(), 1, Targeting.Slot_SelfSlot),
                    //Effects.GenerateEffect(ScriptableObject.CreateInstance<ReplacementDamageEffect>(), 8, Slots.Front)
                },
                Visuals = CustomVisuals.GetVisuals("Salt/Crush"),
                AnimationTarget = Slots.Front,
            };
            Replace.AddIntentsToTarget(Slots.Front, [IntentType_GameIDs.Mana_Modify.ToString()]);
            Replace.AddIntentsToTarget(Slots.Self, ["Mana_Generate"]);

            //ADD ENEMY
            lobotomy.AddEnemyAbilities(new EnemyAbilityInfo[]
            {
                shock.GenerateEnemyAbility(true),
                illuminate.GenerateEnemyAbility(true),
                Replace.GenerateEnemyAbility(true),
                bins.GenerateEnemyAbility(true),
            });
            lobotomy.AddEnemy(true, true);
            lobotomy.enemy.AddToSynodPool();
            lobotomy.enemy.AddToEcstasyPool();
        }
    }
}
