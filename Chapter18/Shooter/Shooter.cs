using BrutalAPI;
using SaltEnemies_Reseasoned;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SaltsEnemies_Reseasoned
{
    public static class Shooter
    {
        public static void Add()
        {
            Enemy skeleton = new Enemy("Skeleton Shooter", "SkeletonShooter_EN")
            {
                Health = 20,
                HealthColor = Pigments.Grey,
                CombatSprite = ResourceLoader.LoadSprite("ShooterIcon.png"),
                OverworldAliveSprite = ResourceLoader.LoadSprite("ShooterWorld.png", new Vector2(0.5f, 0f), 32),
                OverworldDeadSprite = ResourceLoader.LoadSprite("ShooterDead.png", new Vector2(0.5f, 0f), 32),
                DamageSound = "event:/Hawthorne/Noisy/Bone_Hit",
                DeathSound = "event:/Hawthorne/Noisy/Bone_Death",
            };

            ParticleSystem gibs = SaltsReseasoned.Meow.LoadAsset<GameObject>("assets/giblets/Shooter_Gibs.prefab").GetComponent<ParticleSystem>();
            gibs.transform.Find("Front1").gameObject.AddComponent<ShooterGibsManager>().SetTargetSystem(gibs.transform.Find("Front1").GetComponent<ParticleSystem>());
            gibs.transform.Find("Front2").gameObject.AddComponent<ShooterGibsManager>().SetTargetSystem(gibs.transform.Find("Front2").GetComponent<ParticleSystem>());
            gibs.transform.Find("Back1").gameObject.AddComponent<ShooterGibsManager>().SetTargetSystem(gibs.transform.Find("Back1").GetComponent<ParticleSystem>());
            gibs.transform.Find("Back2").gameObject.AddComponent<ShooterGibsManager>().SetTargetSystem(gibs.transform.Find("Back2").GetComponent<ParticleSystem>());

            skeleton.PrepareEnemyPrefab("assets/enemie/Shooter_Enemy.prefab", SaltsReseasoned.Meow, gibs);

            //sniper
            ExtraAttackPassiveAbility baseExtra = LoadedAssetsHandler.GetEnemy("Xiphactinus_EN").passiveAbilities[1] as ExtraAttackPassiveAbility;
            ExtraAttackPassiveAbility sniper = ScriptableObject.Instantiate<ExtraAttackPassiveAbility>(baseExtra);
            sniper._passiveName = "Sniper";
            sniper._enemyDescription = "This enemy will peform the extra ability \"Sniper\" each turn.";
            Ability bonus = new Ability("Sniper_A");
            bonus.Name = "Sniper";
            bonus.Description = "Summon a Skeleton Head.";
            bonus.Priority = Priority.Slow;
            bonus.Effects = new EffectInfo[1];
            SpawnEnemyByStringNameEffect spawn = ScriptableObject.CreateInstance<SpawnEnemyByStringNameEffect>();
            spawn.enemyName = "SkeletonHead_EN";
            spawn._spawnTypeID = CombatType_GameIDs.Spawn_Basic.ToString();
            bonus.Effects[0] = Effects.GenerateEffect(spawn, 1, Slots.Self);
            bonus.AddIntentsToTarget(Slots.Self, IntentType_GameIDs.Other_Spawn.ToString().SelfArray());
            bonus.Visuals = CustomVisuals.GetVisuals("Salt/Curse");
            bonus.AnimationTarget = Slots.Self;
            bonus.Rarity = Rarity.CreateAndAddCustomRarityToPool("sniper_0", 0);
            AbilitySO ability = bonus.GenerateEnemyAbility(true).ability;
            sniper._extraAbility.ability = ability;

            //diviner
            PerformEffectPassiveAbility escape = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            escape.name = "Diviner_PA";
            escape._passiveName = "Diviner";
            escape.passiveIcon = ResourceLoader.LoadSprite("DivinerPassive.png");
            escape.m_PassiveID = "Diviner_PA";
            escape._enemyDescription = "On being directly damaged, even if the damage was fatal, move to a random unoccupied position if possible.";
            escape._characterDescription = escape._enemyDescription;
            escape._triggerOn = [TriggerCalls.OnDirectDamaged];
            escape.conditions = [];
            escape.effects = [Effects.GenerateEffect(ScriptableObject.CreateInstance<MoveToRandomEmptyTileEffect>(), 1, Slots.Self)];

            skeleton.AddPassives(new BasePassiveAbilitySO[] { escape });//consider forgetful or something

            BaseCombatTargettingSO selfTop = TargettingSelf_NotSlot.Create();

            //coward
            IsFrontTargetCondition front = ScriptableObject.CreateInstance<IsFrontTargetCondition>();
            front.returnTrue = true;
            Ability coward = new Ability("Coward_A")
            {
                Name = "Coward",
                Description = "If there is an Opposing party member, apply 7 Shield to this enemy's position.\nSummon a Skeleton Head.",
                Rarity = Rarity.Uncommon,
                Effects = new EffectInfo[]
                {
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<ExtraVariableForNextEffect>(), 1, Slots.Self, front),
                    Effects.GenerateEffect(BasicEffects.GetVisuals("Weep_A", false, Slots.Self), 1, Slots.Self, BasicEffects.DidThat(true)),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 7, Slots.Self, BasicEffects.DidThat(true, 2)),
                    Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/Curse", false, Slots.Self)),
                    Effects.GenerateEffect(spawn, 1, Slots.Self),
                },
                Visuals = null,
                AnimationTarget = Slots.Self,
            };
            coward.AddIntentsToTarget(Slots.Self, ["Field_Shield"]);
            coward.AddIntentsToTarget(selfTop, ["Other_Spawn"]);

            AnimationVisualsByTargetEffect notif = ScriptableObject.CreateInstance<AnimationVisualsByTargetEffect>();
            notif._visuals = CustomVisuals.GetVisuals("Salt/Notif");

            //opportunist
            Ability opportunist = new Ability("Opportunist_A")
            {
                Name = "Opportunist",
                Description = "If there is an Opposing party member, apply 4 Shield on the Left and Right enemy positions and move Left or Right.\nSummon a Skeleton Head.",
                Rarity = Rarity.Uncommon,
                Effects = new EffectInfo[]
                {
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<ExtraVariableForNextEffect>(), 1, Slots.Self, front),
                    Effects.GenerateEffect(notif, 1, Slots.Self, BasicEffects.DidThat(true)),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 4, Slots.Sides, BasicEffects.DidThat(true, 2)),
                    Effects.GenerateEffect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, Slots.Self, BasicEffects.DidThat(true, 3)),
                    Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/Curse", false, Slots.Self)),
                    Effects.GenerateEffect(spawn, 1, Slots.Self),
                },
                Visuals = null,
                AnimationTarget = Slots.Self,
            };
            opportunist.AddIntentsToTarget(Slots.Sides, IntentType_GameIDs.Field_Shield.ToString().SelfArray());
            opportunist.AddIntentsToTarget(Slots.Self, ["Swap_Sides"]);
            opportunist.AddIntentsToTarget(selfTop, ["Other_Spawn"]);

            Ability sneak = new Ability("Sneak", "Sk_Sneak_A");
            sneak.Description = "Deal a Painful amount of damage to the Opposing party member and move them Left or Right.\nSummon a Skeleton Head.";
            sneak.Rarity = Rarity.CreateAndAddCustomRarityToPool("shooter_low", 3);
            sneak.Effects = [
                Effects.GenerateEffect(ScriptableObject.CreateInstance<DamageEffect>(), 5, Slots.Front),
                Effects.GenerateEffect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, Slots.Front),
                Effects.GenerateEffect(BasicEffects.GetVisuals("Salt/Curse", false, Slots.Self)),
                Effects.GenerateEffect(spawn, 1, Slots.Self),
                ];
            sneak.Visuals = Visuals.Bash;
            sneak.AnimationTarget = Slots.Front;
            sneak.AddIntentsToTarget(Slots.Front, ["Damage_3_6", "Swap_Sides"]);
            sneak.AddIntentsToTarget(selfTop, ["Other_Spawn"]);

            //bash
            EnemyAbilityInfo bash = new EnemyAbilityInfo()
            {
                ability = LoadedAssetsHandler.GetEnemyAbility("Bash_A"),
                rarity = Rarity.GetCustomRarity("rarity5")
            };

            //ADD ENEMY
            skeleton.AddEnemyAbilities(new EnemyAbilityInfo[]
            {
                coward.GenerateEnemyAbility(true),
                opportunist.GenerateEnemyAbility(true),
                sneak.GenerateEnemyAbility(true),
            });
            skeleton.AddEnemy(true, true);
            skeleton.enemy.AddToSynodPool();
            skeleton.enemy.AddToEcstasyPool();
        }
    }
}
