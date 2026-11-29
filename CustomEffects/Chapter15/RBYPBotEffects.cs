using BrutalAPI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SaltEnemies_Reseasoned
{
    //make pimples DONE
    //make ability selector DONE
    //make override color effect. but dont make it override actually just make the damn bots not pure. which they arent?? lol
    //make specials
    public class AbilitySelector_Bots : BaseAbilitySelectorSO
    {
        [Header("Special Abilities")]
        [SerializeField]
        public string[] Isolate = new string[0];
        public string NoAlone;

        public override bool UsesRarity => true;

        public override int GetNextAbilitySlotUsage(List<CombatAbility> abilities, IUnit unit)
        {
            int maxExclusive1 = 0;
            int maxExclusive2 = 0;
            List<int> intList1 = new List<int>();
            List<int> intList2 = new List<int>();
            for (int index = 0; index < abilities.Count; ++index)
            {
                if (this.ShouldBeIgnored(abilities[index], unit))
                {
                    maxExclusive2 += abilities[index].rarity.rarityValue;
                    intList2.Add(index);
                }
                else
                {
                    maxExclusive1 += abilities[index].rarity.rarityValue;
                    intList1.Add(index);
                }
            }
            int num1 = UnityEngine.Random.Range(0, maxExclusive1);
            int num2 = 0;
            foreach (int index in intList1)
            {
                num2 += abilities[index].rarity.rarityValue;
                if (num1 < num2)
                {
                    if (Isolate.Contains(abilities[index].ability.name)) unit.SimpleSetStoredValue(UnitStoredValueNames_GameIDs.DemonCoreW.ToString(), 1);
                    else unit.SimpleSetStoredValue(UnitStoredValueNames_GameIDs.DemonCoreW.ToString(), 0);
                    return index;
                }
            }
            int num3 = UnityEngine.Random.Range(0, maxExclusive2);
            int num4 = 0;
            foreach (int index in intList2)
            {
                num4 += abilities[index].rarity.rarityValue;
                if (num3 < num4)
                {
                    if (Isolate.Contains(abilities[index].ability.name)) unit.SimpleSetStoredValue(UnitStoredValueNames_GameIDs.DemonCoreW.ToString(), 1);
                    else unit.SimpleSetStoredValue(UnitStoredValueNames_GameIDs.DemonCoreW.ToString(), 0);
                    return index;
                }
            }
            return -1;
        }

        public bool ShouldBeIgnored(CombatAbility ability, IUnit unit)
        {
            string name = ability.ability.name;

            int friends = 0;
            if (!unit.IsUnitCharacter)
            {
                foreach (EnemyCombat enemy in CombatManager.Instance._stats.EnemiesOnField.Values) if (enemy.HealthColor.SharesPigmentColor(unit.HealthColor)) friends++;
            }
            else
            {
                foreach (CharacterCombat chara in CombatManager.Instance._stats.CharactersOnField.Values) if (chara.HealthColor.SharesPigmentColor(unit.HealthColor)) friends++;
            }
            if (name == NoAlone && friends <= 0) return true; 

            return unit.SimpleGetStoredValue(UnitStoredValueNames_GameIDs.DemonCoreW.ToString()) == 1 && Isolate.Contains(name);
        }
    }
    public class RandomizeTargetHealthColorsNotSameEffect : EffectSO
    {
        public List<ManaColorSO> options;
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            if (options == null)
            {
                options = new List<ManaColorSO>() { Pigments.Red, Pigments.Blue, Pigments.Yellow, Pigments.Purple };
            }
            foreach (TargetSlotInfo target in targets)
            {
                if (target.HasUnit && target.Unit.SlotID != caster.SlotID && target.Unit.HealthColor == caster.HealthColor)
                {
                    List<ManaColorSO> list = new List<ManaColorSO>(options);
                    if (list.Contains(target.Unit.HealthColor)) list.Remove(target.Unit.HealthColor);

                    if (target.Unit.ChangeHealthColor(list.GetRandom())) exitAmount++;
                }
            }
            return exitAmount > 0;
        }
        public static RandomizeTargetHealthColorsNotSameEffect Create(bool grey = false)
        {
            RandomizeTargetHealthColorsNotSameEffect ret = ScriptableObject.CreateInstance<RandomizeTargetHealthColorsNotSameEffect>();
            ret.options = new List<ManaColorSO>() { Pigments.Red, Pigments.Blue, Pigments.Yellow, Pigments.Purple };
            if (grey) ret.options.Add(Pigments.Grey);
            return ret;
        }
    }
    public class TargettingBySameHealthColor : Targetting_ByUnit_Side
    {
        public override TargetSlotInfo[] GetTargets(SlotsCombat slots, int casterSlotID, bool isCasterCharacter)
        {
            CombatSlot self = null;
            if (isCasterCharacter)
            {
                foreach (CombatSlot slot in slots.CharacterSlots) if (slot.SlotID == casterSlotID)
                    {
                        self = slot;
                        break;
                    }
            }
            else
            {
                foreach (CombatSlot slot in slots.EnemySlots) if (slot.SlotID == casterSlotID)
                    {
                        self = slot;
                        break;
                    }
            }
            if (self == null) return new TargetSlotInfo[0];
            if (!self.HasUnit) return new TargetSlotInfo[0];
            TargetSlotInfo[] source = base.GetTargets(slots, casterSlotID, isCasterCharacter);
            List<TargetSlotInfo> ret = new List<TargetSlotInfo>();
            foreach (TargetSlotInfo target in source)
            {
                if (target.HasUnit && target.Unit.HealthColor == self.Unit.HealthColor) ret.Add(target);
            }
            return ret.ToArray();
        }
        public static TargettingBySameHealthColor Create(bool allies, bool allslots = false, bool ignorecast = false)
        {
            TargettingBySameHealthColor ret = ScriptableObject.CreateInstance<TargettingBySameHealthColor>();
            ret.getAllies = allies;
            ret.getAllUnitSlots = allslots;
            ret.ignoreCastSlot = ignorecast;
            return ret;
        }
    }
    public class ChangeHealthColorEffect : EffectSO
    {
        public ManaColorSO color;

        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i].HasUnit && targets[i].Unit.ChangeHealthColor(color))
                {
                    exitAmount++;
                }
            }

            return exitAmount > 0;
        }

        public static ChangeHealthColorEffect Create(ManaColorSO color)
        {
            ChangeHealthColorEffect ret = ScriptableObject.CreateInstance<ChangeHealthColorEffect>();
            ret.color = color;
            return ret;
        }
    }
    public class ChangeTargetHealthColorCasterHealthColorEffect : ChangeHealthColorEffect
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            color = caster.HealthColor;
            return base.PerformEffect(stats, caster, targets, areTargetSlots, entryVariable, out exitAmount);
        }
    }
    public class TargettingByUsedBlue : Targetting_ByUnit_Side
    {
        public override TargetSlotInfo[] GetTargets(SlotsCombat slots, int casterSlotID, bool isCasterCharacter)
        {
            if (PigmentUsedCollector.UsedBlue == null) return new TargetSlotInfo[0];
            TargetSlotInfo[] source = base.GetTargets(slots, casterSlotID, isCasterCharacter);
            List<TargetSlotInfo> ret = new List<TargetSlotInfo>();
            foreach (TargetSlotInfo target in source)
            {
                if (target.HasUnit && PigmentUsedCollector.UsedBlue.Contains(target.Unit.ID)) ret.Add(target);
            }
            return ret.ToArray();
        }
        public static TargettingByUsedBlue Create(bool allies, bool allslots = false, bool ignorecast = false)
        {
            TargettingByUsedBlue ret = ScriptableObject.CreateInstance<TargettingByUsedBlue>();
            ret.getAllies = allies;
            ret.getAllUnitSlots = allslots;
            ret.ignoreCastSlot = ignorecast;
            return ret;
        }
    }
    public class TargettingByUsedYellow : Targetting_ByUnit_Side
    {
        public override TargetSlotInfo[] GetTargets(SlotsCombat slots, int casterSlotID, bool isCasterCharacter)
        {
            if (PigmentUsedCollector.UsedYellow == null) return new TargetSlotInfo[0];
            TargetSlotInfo[] source = base.GetTargets(slots, casterSlotID, isCasterCharacter);
            List<TargetSlotInfo> ret = new List<TargetSlotInfo>();
            foreach (TargetSlotInfo target in source)
            {
                if (target.HasUnit && PigmentUsedCollector.UsedYellow.Contains(target.Unit.ID)) ret.Add(target);
            }
            return ret.ToArray();
        }
        public static TargettingByUsedYellow Create(bool allies, bool allslots = false, bool ignorecast = false)
        {
            TargettingByUsedYellow ret = ScriptableObject.CreateInstance<TargettingByUsedYellow>();
            ret.getAllies = allies;
            ret.getAllUnitSlots = allslots;
            ret.ignoreCastSlot = ignorecast;
            return ret;
        }
    }
    public class RandomizeAllPurpleAndNonPurpleEffect : EffectSO
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            ManaColorSO[] options = new ManaColorSO[] { Pigments.Red, Pigments.Blue, Pigments.Yellow };
            List<int> list = new List<int>();
            List<ManaColorSO> list2 = new List<ManaColorSO>();
            ManaBarSlot[] manaBarSlots = stats.MainManaBar.ManaBarSlots;
            foreach (ManaBarSlot manaBarSlot in manaBarSlots)
            {
                if (!manaBarSlot.IsEmpty && manaBarSlot.ManaColor == Pigments.Purple)
                {
                    int num = UnityEngine.Random.Range(0, options.Length);
                    manaBarSlot.SetMana(options[num]);
                    list.Add(manaBarSlot.SlotIndex);
                    list2.Add(options[num]);
                }
                else if (!manaBarSlot.IsEmpty && manaBarSlot.ManaColor != Pigments.Purple)
                {
                    manaBarSlot.SetMana(Pigments.Purple);
                    list.Add(manaBarSlot.SlotIndex);
                    list2.Add(Pigments.Purple);
                }
            }

            if (list.Count > 0)
            {
                CombatManager.Instance.AddUIAction(new ModifyManaSlotsUIAction(stats.MainManaBar.ID, list.ToArray(), list2.ToArray()));
            }
            exitAmount = list.Count;
            return exitAmount > 0;
        }
    }
    public class RandomizeHealthColorAndNonHealthColorEffect : EffectSO
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            List<ManaColorSO> options = new List<ManaColorSO>() { Pigments.Red, Pigments.Blue, Pigments.Yellow, Pigments.Purple };
            if (options.Contains(caster.HealthColor)) options.Remove(caster.HealthColor);
            List<int> list = new List<int>();
            List<ManaColorSO> list2 = new List<ManaColorSO>();
            ManaBarSlot[] manaBarSlots = stats.MainManaBar.ManaBarSlots;
            foreach (ManaBarSlot manaBarSlot in manaBarSlots)
            {
                if (!manaBarSlot.IsEmpty && manaBarSlot.ManaColor == caster.HealthColor)
                {
                    int num = UnityEngine.Random.Range(0, options.Count);
                    manaBarSlot.SetMana(options[num]);
                    list.Add(manaBarSlot.SlotIndex);
                    list2.Add(options[num]);
                }
                else if (!manaBarSlot.IsEmpty && manaBarSlot.ManaColor != caster.HealthColor)
                {
                    manaBarSlot.SetMana(caster.HealthColor);
                    list.Add(manaBarSlot.SlotIndex);
                    list2.Add(caster.HealthColor);
                }
            }

            if (list.Count > 0)
            {
                CombatManager.Instance.AddUIAction(new ModifyManaSlotsUIAction(stats.MainManaBar.ID, list.ToArray(), list2.ToArray()));
            }
            exitAmount = list.Count;
            return exitAmount > 0;
        }
    }

    public class CasterForgetAbilityEffect : EffectSO
    {
        public string ability;
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            if (caster is EnemyCombat enemy)
            {
                enemy.ForgetAbility(ability);
                return true;
            }
            return false;
        }
        public static CasterForgetAbilityEffect Create(string abil)
        {
            CasterForgetAbilityEffect ret = ScriptableObject.CreateInstance<CasterForgetAbilityEffect>();
            ret.ability = abil;
            return ret;
        }
    }


    public class RemoveTargetSpecifiedAbilitiesEffect : EffectSO
    {
        public string ability;
        public bool ShowPopup;
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;

            foreach (TargetSlotInfo target in targets)
            {
                if (target.HasUnit)
                {
                    if (target.Unit is CharacterCombat chara)
                    {
                        for (int i = 0; i < chara.CombatAbilities.Count; i++)
                        {
                            AbilitySO abil = chara.CombatAbilities[i].ability;
                            if (abil.name != ability) continue;

                            chara.CombatAbilities.RemoveAt(i);

                            if (ShowPopup) CombatManager.Instance.AddUIAction(new DestroyAbilityUIAction(chara.ID, chara.IsUnitCharacter, abil._abilityName, abil.abilitySprite));

                            exitAmount++;

                            break;
                        }

                        CombatManager.Instance.AddUIAction(new CharacterUpdateAllAttacksUIAction(chara.ID, chara.CombatAbilities.ToArray()));
                    }//chara
                    else if (target.Unit is EnemyCombat enemy)
                    {
                        //remove abilities
                        for (int i = 0; i < enemy.Abilities.Count; i++)
                        {
                            AbilitySO abil = enemy.Abilities[i].ability;
                            if (abil.name != ability) continue;

                            enemy.Abilities.RemoveAt(i);

                            if (ShowPopup) CombatManager.Instance.AddUIAction(new DestroyAbilityUIAction(enemy.ID, enemy.IsUnitCharacter, abil._abilityName, abil.abilitySprite));

                            exitAmount++;


                            //update timeline ids
                            List<int> turns_removed = [];

                            for (int index = stats.timeline.Round.Count - 1; index >= stats.timeline.CurrentTurn; index--)
                            {
                                if (stats.timeline.Round[index].isPlayer) continue;

                                if (stats.timeline.Round[index].turnUnit == enemy)
                                {
                                    if (stats.timeline.Round[index].abilitySlot == index)
                                    {
                                        stats.timeline.Round.RemoveAt(index);
                                        enemy.TurnsInTimeline--;
                                        turns_removed.Add(index);
                                    }
                                    else if (stats.timeline.Round[index].abilitySlot > index)
                                    {
                                        TurnInfo turn = stats.timeline.Round[index];
                                        turn.abilitySlot -= 1;
                                        stats.timeline.Round[index] = turn;

                                        TimelineInfo timeline = stats.combatUI._TimelineHandler.TimelineSlotInfo[index];
                                        timeline.abilitySlotID = turn.abilitySlot;
                                        stats.combatUI._TimelineHandler.TimelineSlotInfo[index] = timeline;
                                    }
                                }
                            }

                            CombatManager.Instance.AddUIAction(new RemoveSlotTimelineUIAction(turns_removed.ToArray()));
                            CombatManager.Instance.AddUIAction(new UpdateTimelinePointerUIAction(stats.timeline.CurrentTurn));

                            CombatManager.Instance.AddUIAction(new EnemyUpdateAllAttacksUIAction(enemy.ID, enemy.Abilities.ToArray()));

                            break;
                        }
                    }//enemy
                }
            }

            return exitAmount > 0;
        }
    }


    public class DestroyAbilityUIAction : CombatAction
    {
        public int _id;

        public string _itemName;

        public bool _isChara;

        public Sprite _itemSprite;

        public DestroyAbilityUIAction(int id, bool isChara, string name, Sprite sprite = null)
        {
            _id = id;
            _isChara = isChara;
            _itemName = name;
            _itemSprite = sprite;
        }

        public override IEnumerator Execute(CombatStats stats)
        {
            yield return stats.combatUI.ShowPassiveInformation(_id, _isChara, _itemName + " Removed", stats.audioController.itemConsumed, _itemSprite);
        }
    }
}
