using BrutalAPI;
using SaltEnemies_Reseasoned;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SaltsEnemies_Reseasoned
{
    public static class Jabberwocky
    {
        public static void Add()
        {
            Enemy jabber = new Enemy("Jabberwocky", "Jabberwocky_EN")
            {
                Health = 14,
                HealthColor = Pigments.Red,
                CombatSprite = ResourceLoader.LoadSprite("JabberIcon.png"),
                OverworldAliveSprite = ResourceLoader.LoadSprite("JabberWorld.png", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("JabberDead.png", new Vector2(0.5f, 0f), 32),
                DamageSound = LoadedAssetsHandler.GetEnemy("Indicator_EN").damageSound,
                DeathSound = LoadedAssetsHandler.GetEnemy("Indicator_EN").deathSound,
            };
            jabber.PrepareEnemyPrefab("Assets/Item/Jabber_Enemy.prefab", SaltsReseasoned.Meow, SaltsReseasoned.Meow.LoadAsset<GameObject>("Assets/Item/Jabber_Gibs.prefab").GetComponent<ParticleSystem>());

            ObserverPassive observer = ScriptableObject.CreateInstance<ObserverPassive>();
            observer.name = "Observer_Snatch_PA";
            observer._passiveName = "Snatch";
            observer.m_PassiveID = "Observer_PA";
            observer.passiveIcon = ResourceLoader.LoadSprite("ObserverPassive.png");
            observer._enemyDescription = "Whenever a party member moves in front of this enemy, queue the ability \"Snatch.\"";
            observer._characterDescription = "nah";
            observer._triggerOn = [(TriggerCalls)AmbushManager.Patiently];
            observer.conditions = [];

            Ability snatch = new Ability("Snatch", "Snatch_A");
            snatch.Description = "Deal a Painful amount of damage to the Opposing party member.\nMove Left or Right.";
            snatch.Rarity = Rarity.Impossible;
            snatch.Effects = [
                Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 5, Slots.Front),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, Slots.Self)
                ];
            snatch.AddIntentsToTarget(Slots.Front, ["Damage_3_6"]);
            snatch.AddIntentsToTarget(Slots.Self, ["Swap_Sides"]);
            snatch.AnimationTarget = Slots.Front;
            snatch.Visuals = Visuals.Talons;

            observer._extraAbility = new ExtraAbilityInfo()
            {
                rarity = Rarity.Impossible,
                ability = snatch.GenerateEnemyAbility(true).ability,
                cost = []
            };

            jabber.AddPassives(new BasePassiveAbilitySO[] { observer });

            Ability snype = new Ability("Snype", "Snype_A");
            snype.Description = "Might deal a Painful amount of damage to the Far Far Left and Far Far Right party members.\nMove the Left party member Right.";
            snype.Rarity = Rarity.Uncommon;
            snype.Effects = [
                Effects.GenerateEffect(ChanceZeroDamageEffect.Create(0.5f), 4, Slots.SlotTarget([-3, 3], false)),
                Effects.GenerateEffect(BasicEffects.GetVisuals("Slap_A", true, Slots.Left)),
                Effects.GenerateEffect(BasicEffects.GoRight, 1, Slots.Left)
                ];
            snype.AddIntentsToTarget(Slots.SlotTarget([-3, 3], false), ["Misc_Hidden", "Damage_3_6"]);
            snype.AddIntentsToTarget(Slots.Left, ["Swap_Right"]);
            snype.Visuals = CustomVisuals.GetVisuals("Salt/Gunshot");
            snype.AnimationTarget = Slots.SlotTarget([-3, 3], false);

            Ability bander = new Ability("Bander", "Bander_A");
            bander.Description = "Focus this enemy and gain 2 Dodge.\nMove the Right party member Left.";
            bander.Rarity = Rarity.GetCustomRarity("rarity5");
            bander.Effects = [
                Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyFocusedEffect>(), 1, Slots.Self),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyDodgeEffect>(), 2, Slots.Self),
                Effects.GenerateEffect(BasicEffects.GetVisuals("Slap_A", true, Slots.Right)),
                Effects.GenerateEffect(BasicEffects.GoLeft, 1, Slots.Right),
                ];
            bander.AddIntentsToTarget(Slots.Self, ["Status_Focused", Dodge.Intent]);
            bander.AddIntentsToTarget(Slots.Right, ["Swap_Left"]);
            bander.AnimationTarget = Slots.Self;
            bander.Visuals = CustomVisuals.GetVisuals("Salt/Whisper");

            Ability frimble = new Ability("Frimble", "Frimble_A");
            frimble.Description = "If this enemy is not Opposing a party member, move Left or Right and deal a Painful amount of damage to the Opposing party member.\nHeal and Curse this enemy.";
            frimble.Rarity = Rarity.Uncommon;
            frimble.Effects = [
                Effects.GenerateEffect(ScriptableObject.CreateInstance<HasUnitEffect>(), 1, Slots.Front),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, Slots.Self, BasicEffects.DidThat(false)),
                Effects.GenerateEffect(BasicEffects.GetVisuals("Talons_A", false, Slots.Front), 0, null, BasicEffects.DidThat(false, 2)),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 4, Slots.Front, BasicEffects.DidThat(false, 3)),
                Effects.GenerateEffect(BasicEffects.GetVisuals("Entrenched_1_A", true, Slots.Self), 0, null, BasicEffects.DidThat(true, 4)),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<HealEffect>(), 8, Slots.Self),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyCursedEffect>(), 1, Slots.Self),
                ];
            frimble.AddIntentsToTarget(Slots.Front, ["Misc_Hidden"]);
            frimble.AddIntentsToTarget(Slots.Self, ["Swap_Sides"]);
            frimble.AddIntentsToTarget(Slots.Front, ["Damage_3_6"]);
            frimble.AddIntentsToTarget(Slots.Self, ["Heal_5_10", "Status_Cursed"]);
            frimble.AnimationTarget = Slots.Self;
            frimble.Visuals = null;

            //ADD ENEMY
            jabber.AddEnemyAbilities(new EnemyAbilityInfo[]
            {
                snype.GenerateEnemyAbility(true),
                bander.GenerateEnemyAbility(true),
                frimble.GenerateEnemyAbility(true),
            });
            jabber.SilentAddEnemy(true, true);
            jabber.enemy.AddToSynodPool();
            jabber.enemy.AddToEcstasyPool();
        }
    }
}
