using BrutalAPI;
using MonoMod.RuntimeDetour;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System;
using UnityEngine;
using SaltsEnemies_Reseasoned;

namespace SaltEnemies_Reseasoned
{
    public static class ShinyHandler
    {
        public static bool added = false;
        public static bool enteredCombat = false;

        public static string InRunData => "SpawnedCoinHunter";
        public static void Setup()
        {
            IDetour hook = new Hook(typeof(GameInformationHolder).GetMethod(nameof(GameInformationHolder.PostCombatProcess), ~BindingFlags.Default), typeof(ShinyHandler).GetMethod(nameof(GameInformationHolder_PostCombatProcess), ~BindingFlags.Default));
        }

        public static CombatResultsInformation GameInformationHolder_PostCombatProcess(Func<GameInformationHolder, CombatResultsInformation> orig, GameInformationHolder self)
        {
            CombatResultsInformation ret = orig(self);

            if (self.Run.PlayerCurrency >= 60 && self.Run.CurrentZoneDB.ZoneName == ZoneNames_GameIDs.Orpheum.ToString() && !self.Run.inGameData.GetBoolData(InRunData))
            {
                if (self.HardMode && Gatekeeper.AllowEnemy("CoinHunter_EN") && !enteredCombat)
                {
                    RunZoneData runZoneData = self.Run.zoneData[self.Run.CurrentZoneID];
                    ZoneDataBaseSO zoneDataBaseSO = runZoneData.LoadZoneDB();
                    if (zoneDataBaseSO is ZoneBGDataBaseSO zone)
                    {
                        zone._zoneData = runZoneData;
                        zone.GenerateSpecificEnemyCard("hard", Orph.H.Shiny.Hard);
                    }

                    self.Run.inGameData.SetBoolData(InRunData, true);
                }
            }

            return ret;
        }

        public static int chance()
        {
            int ret = 0;
            try
            {
                if (CombatManager.Instance._stats.TurnsPassed >= 1) ret += 4;
                if (CombatManager.Instance._stats.TurnsPassed >= 2) ret /= 2;
                if (CombatManager.Instance._stats.TurnsPassed >= 4) ret /= 2;
                if (CombatManager.Instance._stats.TurnsPassed >= 8) return 0;

                if (CombatManager.Instance._stats.PlayerCurrency >= 128) ret *= 10;
            }
            catch
            {
                Debug.LogError("not in combat");
                return 0;
            }
            return Math.Max(0, ret);
        }
        public static void ForOnTurnStart(Action<CombatStats> orig, CombatStats self)
        {
            orig(self);
            if (!self.InfoHolder.HardMode) return;
            if (!Gatekeeper.AllowEnemy("CoinHunter_EN")) return;
            //Debug.Log("entered");
            if (UnityEngine.Random.Range(0, 100) < chance() && CombatManager.Instance._stats.PlayerCurrency >= 32 && !enteredCombat)
            {
                //Debug.Log("a");

                //Debug.Log("b");
                Targetting_ByUnit_Side allEnemy = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
                allEnemy.getAllies = false;
                allEnemy.getAllUnitSlots = true;
                EffectInfo effort1 = Effects.GenerateEffect(ScriptableObject.CreateInstance<SpawmShinyEffect>(), 1, Targeting.GenerateSlotTarget(new int[9] { -4, -3, -2, -1, 0, 1, 2, 3, 4 }, false));
                CombatManager.Instance.AddSubAction(new EffectAction(new EffectInfo[] { effort1 }, CombatManager.Instance._stats.CharactersOnField.First().Value));
            }
        }
    }
    public class SpawmShinyEffect : EffectSO
    {
        public override bool PerformEffect(
          CombatStats stats,
          IUnit caster,
          TargetSlotInfo[] targets,
          bool areTargetSlots,
          int entryVariable,
          out int exitAmount)
        {
            exitAmount = 0;

            if (stats.BundleDifficulty == BundleDifficulty.Boss)
            {
                return false;
            }

            foreach (TargetSlotInfo target in targets)
            {
                if (target.HasUnit)
                {
                    if (target.Unit.MaximumHealth >= 80)
                    {
                        return false;
                    }
                    if (target.Unit is EnemyCombat enemy)
                    {
                        if (enemy.Enemy == LoadedAssetsHandler.GetEnemy("Bronzo1_EN"))
                            return false;
                        if (enemy.Enemy == LoadedAssetsHandler.GetEnemy("Bronzo2_EN"))
                            return false;
                        if (enemy.Enemy == LoadedAssetsHandler.GetEnemy("Bronzo3_EN"))
                            return false;
                        if (enemy.Enemy == LoadedAssetsHandler.GetEnemy("Bronzo4_EN"))
                            return false;
                        if (enemy.Enemy == LoadedAssetsHandler.GetEnemy("Bronzo5_EN"))
                            return false;
                    }
                }
            }

            //Debug.Log("effect");
            foreach (TargetSlotInfo target in targets)
            {
                //Debug.Log("slot");
                if (!target.HasUnit)
                {
                    //Debug.Log("empty");
                    //ShinyHandler.Add();
                    CombatManager.Instance.AddSubAction(new SpawnEnemyAction(LoadedAssetsHandler.GetEnemy("CoinHunter_EN"), -1, false, trySpawnAnyways: false, CombatType_GameIDs.Spawn_Basic.ToString()));
                    ShinyHandler.enteredCombat = true;
                    return true;
                }
            }

            return false;
        }
    }

    public class StealCoinsFromTargetEffect : EffectSO
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            foreach (TargetSlotInfo target in targets)
            {
                if (target.HasUnit)
                {
                    int num = stats.TryLoseCurrency(entryVariable, true);
                    CombatManager.Instance.AddUIAction(new PlayCurrencyEffectUIAction(target.Unit.ID, target.Unit.IsUnitCharacter, -num, isMultiplier: false));
                    exitAmount += num;
                }
            }
            return exitAmount > 0;
        }
    }
    public class NoPartyFavoredEffectCondition : EffectConditionSO
    {
        public override bool MeetCondition(IUnit caster, EffectInfo[] effects, int currentIndex)
        {
            foreach (CharacterCombat chara in CombatManager.Instance._stats.CharactersOnField.Values)
            {
                if (chara.ContainsStatusEffect(Favor.StatusID)) return false;
            }
            return true;
        }
    }
}
