using BrutalAPI;
using SaltEnemies_Reseasoned;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SaltsEnemies_Reseasoned
{
    public static class Yin
    {
        public static void Add()
        {
            Enemy yin = new Enemy("Yin", "Yin_EN")
            {
                Health = 32,
                HealthColor = Pigments.Purple,
                CombatSprite = ResourceLoader.LoadSprite("YinIcon.png"),
                OverworldAliveSprite = ResourceLoader.LoadSprite("YinWorld.png", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("YinDead.png", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/Hawthorne/Noi3e/YinHit",
                DeathSound = "event:/Hawthorne/Noi3e/YinDie",
            };
            yin.PrepareEnemyPrefab("Assets/enem3/Yin_Enemy.prefab", SaltsReseasoned.Meow, SaltsReseasoned.Meow.LoadAsset<GameObject>("Assets/gib3/Yin_Gibs.prefab").GetComponent<ParticleSystem>());

            //harmony
            ExtraAttackPassiveAbility baseExtra = LoadedAssetsHandler.GetEnemy("Xiphactinus_EN").passiveAbilities[1] as ExtraAttackPassiveAbility;
            ExtraAttackPassiveAbility transform = ScriptableObject.CreateInstance<ExtraAttackPassiveAbility>();
            transform.conditions = baseExtra.conditions;
            transform.passiveIcon = baseExtra.passiveIcon;
            transform.specialStoredData = baseExtra.specialStoredData;
            transform.doesPassiveTriggerInformationPanel = baseExtra.doesPassiveTriggerInformationPanel;
            transform.m_PassiveID = baseExtra.m_PassiveID;
            transform._extraAbility = new ExtraAbilityInfo();
            transform._extraAbility.rarity = baseExtra._extraAbility.rarity;
            transform._extraAbility.cost = baseExtra._extraAbility.cost;
            transform._passiveName = "Harmony";
            transform._enemyDescription = "This enemy will perforn the extra ability \"Harmony\" each turn.";
            transform._characterDescription = baseExtra._characterDescription;
            transform._triggerOn = baseExtra._triggerOn;
            Ability bonus = new Ability("Harmony_A");
            bonus.Name = "Harmony";
            bonus.Description = "Transform into Yang, maintaining current health.\n\"Now you become the sky, while I become the land.\"";
            bonus.Priority = Priority.ExtremelySlow;
            CasterTransformByStringEffect yang = ScriptableObject.CreateInstance<CasterTransformByStringEffect>();
            yang.enemy = "Yang_EN";
            yang._maintainMaxHealth = true;
            yang._fullyHeal = false;
            yang._maintainTimelineAbilities = true;
            bonus.Effects = [Effects.GenerateEffect(yang), Effects.GenerateEffect(ScriptableObject.CreateInstance<FixCasterTimelineIntentsEffect>())];
            bonus.Visuals = CustomVisuals.GetVisuals("Salt/YinYang");
            bonus.AnimationTarget = Slots.Self;
            Intents.CreateAndAddCustom_Basic_IntentToPool("Yang_Yin", ResourceLoader.LoadSprite("YangYinIntent.png"), Color.white);
            bonus.AddIntentsToTarget(Slots.Self, ["Yang_Yin"]);
            AbilitySO ability = bonus.GenerateEnemyAbility(false).ability;
            transform._extraAbility.ability = ability;

            PerformEffectPassiveAbility harmony = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            harmony.name = "Harmony";
            harmony.m_PassiveID = "Discord_Harmony_PA";
            harmony._passiveName = "Harmony";
            harmony.passiveIcon = ResourceLoader.LoadSprite("YangPassive.png");
            harmony._characterDescription = "IDFK";
            harmony._enemyDescription = "At the end of the timeline, transform into Yang.\n\"But the world is more than dark and light.\"";
            harmony.doesPassiveTriggerInformationPanel = true;
            harmony._triggerOn = [StarlessPassiveAbility.Call];
            harmony.conditions = [];
            harmony.effects = [
                Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/YinYang", false, Slots.Self)),
                Effects.GenerateEffect(yang),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<FixCasterTimelineIntentsEffect>()),
                ];

            //splatter
            PerformEffectPassiveAbility splatter = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            splatter._passiveName = "Splatter (1)";
            splatter.passiveIcon = ResourceLoader.LoadSprite("splatter.png");
            splatter._enemyDescription = "On death, produce 1 pigment of this enemy's health color.";
            splatter._characterDescription = "On death, produce 1 pigment of this character's health color.";
            splatter.m_PassiveID = "Splatter_PA";
            splatter.doesPassiveTriggerInformationPanel = true;
            splatter._triggerOn = new TriggerCalls[] { TriggerCalls.OnDeath };
            splatter.effects = new EffectInfo[] { Effects.GenerateEffect(ScriptableObject.CreateInstance<GenerateCasterHealthManaEffect>(), 1, Targeting.Slot_SelfSlot) };

            //fluid dynamics
            PerformEffectPassiveAbility fluids = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            fluids._passiveName = "Fluid Dynamics (1)";
            fluids.name = "FluidDynamics_1_PA";
            fluids.passiveIcon = ResourceLoader.LoadSprite("FluidDynamicsPassive.png");
            fluids.m_PassiveID = "FluidDynamics_PA";
            fluids._enemyDescription = "On death, spill Slip on the Opposing position.";
            fluids._characterDescription = fluids._enemyDescription;
            fluids.doesPassiveTriggerInformationPanel = true;
            fluids.effects = [Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplySlipSlotEffect>(), 1, Slots.Front)];
            fluids.conditions = [];
            fluids._triggerOn = [TriggerCalls.OnDeath];

            //DISABLED
            PerformEffectPassiveAbility disabled = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            disabled._passiveName = "Disabled (23)";
            disabled.passiveIcon = ResourceLoader.LoadSprite("DisabledIcon.png");
            disabled._enemyDescription = "On receiving any damage equal to or over 23, cancel one of this enemy's moves.";
            disabled._characterDescription = "wont work, lol?";
            disabled.m_PassiveID = "Disabled_PA";
            disabled.doesPassiveTriggerInformationPanel = true;
            disabled._triggerOn = new TriggerCalls[] { TriggerCalls.OnDamaged };
            disabled.conditions = new EffectorConditionSO[] { ScriptableObject.CreateInstance<MoreDisabledCondition>() };
            disabled.effects = Effects.GenerateEffect(ScriptableObject.CreateInstance<RemoveTargetTimelineAbilityEffect>(), 1, Slots.Self).SelfArray();

            //substitute
            StatusEffectPassiveAbility substitute = ScriptableObject.CreateInstance<StatusEffectPassiveAbility>();
            substitute._passiveName = "Substitute";
            substitute.m_PassiveID = "Substitute_PA";
            substitute.passiveIcon = ResourceLoader.LoadSprite("DivineSacrifice.png");
            substitute._characterDescription = "placeholder description";
            substitute._enemyDescription = "Permanently inflicts Divine Sacrifice on this enemy.";
            substitute.doesPassiveTriggerInformationPanel = false;
            substitute._triggerOn = new TriggerCalls[] { TriggerCalls.Count };
            substitute._Status = DivineSacrifice.Object;

            //ASPHYXIATION
            AsphyxiationPassiveAbility noOver = ScriptableObject.CreateInstance<AsphyxiationPassiveAbility>();
            noOver._passiveName = "Asphyxiation (6)";
            noOver.passiveIcon = ResourceLoader.LoadSprite("Joeverflow.png");
            noOver.m_PassiveID = "Salt_Asphyxiation_PA";
            noOver._enemyDescription = "Overflow under 6 will not trigger.";
            noOver._characterDescription = "Overflow under 6 will not trigger.";
            noOver.doesPassiveTriggerInformationPanel = false;
            noOver._triggerOn = new TriggerCalls[] { TriggerCalls.Count };
            noOver.ManaCap = 6;


            //Unmasking
            UnmaskPassiveAbility unmask = ScriptableObject.CreateInstance<UnmaskPassiveAbility>();
            unmask._passiveName = "Unmasking (23)";
            unmask.m_PassiveID = "Unmasking_PA";
            unmask.passiveIcon = ResourceLoader.LoadSprite("Unmasking.png");
            unmask._characterDescription = "Upon taking 23 direct damage or higher, remove Confusion and Obscured as passives from this character.";
            unmask._enemyDescription = "Upon taking 23 direct damage or higher, remove Confusion and Obscured as passives from this enemy.";
            unmask.doesPassiveTriggerInformationPanel = false;
            unmask._triggerOn = new TriggerCalls[] { TriggerCalls.OnDirectDamaged };
            unmask._floorVal = 23;

            Passives.PanicAttack._enemyDescription = "On receiving direct damage, reset all bonuses on this enemy for \"Punch\" and \"Tears.\"";

            //Freakout
            PerformEffectPassiveAbility freakout = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            freakout._passiveName = "Freak Out";
            freakout.m_PassiveID = "FreakOut_PA";
            freakout.name = "FreakOut_1_PA";
            freakout.passiveIcon = ResourceLoader.LoadSprite("Freakout.png");
            freakout._enemyDescription = "Upon receiving any damage, apply 0-1 Power to all other enemies.";
            freakout._characterDescription = "Upon receiving any damage, apply 0-1 Power to all other party members.";
            freakout.doesPassiveTriggerInformationPanel = true;
            UnitSideNotLostSheep allAlly = ScriptableObject.CreateInstance<UnitSideNotLostSheep>();
            allAlly.getAllies = true;
            allAlly.getAllUnitSlots = false;
            freakout.effects = new EffectInfo[]
            {
                 Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyPowerRangePlusOneEffect>(), 0, Targeting.Unit_OtherAllies)
            };
            freakout._triggerOn = new TriggerCalls[] { TriggerCalls.OnDamaged };

            //LAZY
            PerformEffectPassiveAbility lazy = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            lazy._passiveName = "Lazy (2)";
            lazy.passiveIcon = ResourceLoader.LoadSprite("Lazy.png");
            lazy._enemyDescription = "When fleeing, this enemy will return after 2 rounds if combat hasn't ended.";
            lazy._characterDescription = "When fleeing, this character will return at the end of the next 2 rounds if combat hasn't ended.";
            lazy.m_PassiveID = ButterflyUnboxer.SkyloftPassive;
            lazy.doesPassiveTriggerInformationPanel = true;
            lazy._triggerOn = new TriggerCalls[] { TriggerCalls.OnFleeting };
            lazy.effects = new EffectInfo[0];
            lazy.conditions = new EffectorConditionSO[] { ScriptableObject.CreateInstance<NotFlitheringCondition>() };

            PerformEffectPassiveAbility altruistic = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            altruistic.name = "Altruistic_1_PA";
            altruistic._passiveName = "Altruistic (1)";
            altruistic.m_PassiveID = "Altruistic_PA";
            altruistic.passiveIcon = ResourceLoader.LoadSprite("AltruisticPassive.png");
            altruistic._enemyDescription = "On being directly damaged, apply 1 Determined to the Opposing party member.";
            altruistic._characterDescription = "On being directly damaged, apply 1 Determined to the Opposing enemy.";
            altruistic.effects = [Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyDeterminedEffect>(), 1, Slots.Front)];
            altruistic._triggerOn = [TriggerCalls.OnDirectDamaged];
            altruistic.conditions = [];

            //addpassives
            yin.AddPassives(new BasePassiveAbilitySO[] { Passives.PanicAttack, Passives.Pure, Passives.Transfusion, Passives.Leaky3, Passives.Unstable, Passives.Slippery, Passives.Infantile, Violent.Generate(5), noOver, Passives.Forgetful, fluids, splatter, Passives.FleetingGenerator(10), disabled, substitute, Passives.Focus, Passives.Anointed1, Passives.Delicate, Passives.EssenceBlue, unmask, Passives.Dying, freakout, lazy, altruistic, harmony });
            yin.AddUnitType("FemaleID");

            //cruel
            Ability cruel = new Ability("Cruel Games", "CruelGames_A");
            cruel.Description = "Deal an Agonizing amount of damage to this enemy, this damage is fully blocked by Shield.\nIf no damage is dealt, inflict 2 Frail on all party members.";
            cruel.Rarity = Rarity.CreateAndAddCustomRarityToPool("yin2", 2);
            cruel.Effects = new EffectInfo[2];
            cruel.Effects[0] = Effects.GenerateEffect(BasicEffects.ShieldBlocked, 10, Slots.Self);
            cruel.Effects[1] = Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 2, Targetting.Everything(false), BasicEffects.DidThat(false));
            cruel.AddIntentsToTarget(Slots.Self, [IntentType_GameIDs.Damage_7_10.ToString()]);
            cruel.AddIntentsToTarget(Targetting.Everything(false), [IntentType_GameIDs.Status_Frail.ToString()]);
            cruel.Visuals = CustomVisuals.GetVisuals("Salt/StarBomb");
            cruel.AnimationTarget = Slots.Self;

            //overthrown
            Ability over = new Ability("Overthrown", "Overthrown_A");
            over.Description = "Deal an Agonizing amount of damage to this enemy, this damage is fully blocked by Shield.\nIf no damage is dealt, Curse the Opposing party member.";
            over.Rarity = Rarity.CreateAndAddCustomRarityToPool("yin8", 8);
            over.Effects = new EffectInfo[2];
            over.Effects[0] = cruel.Effects[0];
            over.Effects[1] = Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyCursedEffect>(), 1, Slots.Front, BasicEffects.DidThat(false));
            over.AddIntentsToTarget(Slots.Self, [IntentType_GameIDs.Damage_7_10.ToString()]);
            over.AddIntentsToTarget(Slots.Front, [IntentType_GameIDs.Status_Cursed.ToString()]);
            over.Visuals = CustomVisuals.GetVisuals("Salt/Door");
            over.AnimationTarget = Slots.Self;


            //ADD ENEMY
            yin.AddEnemyAbilities(new EnemyAbilityInfo[]
            {
                over.GenerateEnemyAbility(true),
                cruel.GenerateEnemyAbility(true),
            });
            yin.AddEnemy(true, true);
            yin.enemy.AddToSynodPool();
            yin.enemy.AddToEcstasyPool();
        }
    }
}
