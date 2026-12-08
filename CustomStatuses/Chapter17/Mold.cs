using BrutalAPI;
using SaltsEnemies_Reseasoned;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SaltEnemies_Reseasoned
{
    public static class Mold
    {
        public static string FieldID => "Mold_ID";
        public static string Intent => "Field_Mold";
        public static MoldFE_SO Object;
        public static void Add()
        {
            SlotStatusEffectInfoSO MoldInfo = ScriptableObject.CreateInstance<SlotStatusEffectInfoSO>();
            MoldInfo.icon = ResourceLoader.LoadSprite("MoldIcon.png");
            MoldInfo._fieldName = "Mold";
            MoldInfo._description = "Mold is easily trampled and reduces by 1 on receiving any damage, healing, or using an ability while in Mold.\nAt the end of the timeline, Mold generates or consumes 1 random Pigment.";
            MoldInfo._applied_SE_Event = "event:/Hawthorne/Misc4/Mold_Apply";
            MoldInfo._removed_SE_Event = LoadedDBsHandler.StatusFieldDB._StatusEffects[StatusField_GameIDs.Scars_ID.ToString()]._EffectInfo.RemovedSoundEvent;
            MoldInfo._updated_SE_Event = LoadedDBsHandler.StatusFieldDB._StatusEffects[StatusField_GameIDs.Scars_ID.ToString()]._EffectInfo.UpdatedSoundEvent;


            GameObject Fool = SaltsReseasoned.saltsAssetBundle.LoadAsset<GameObject>("Assets/Moldy/SmokeChara.prefab").gameObject;
            GameObject FoolPart = SaltsReseasoned.saltsAssetBundle.LoadAsset<GameObject>("Assets/Moldy/MoldChara.prefab").gameObject;
            FoolPart.transform.SetParent(Fool.transform);
            GameObject_CFE_Layout LayoutFool = Fool.AddComponent<GameObject_CFE_Layout>();
            LayoutFool.m_Front = new RectTransform[] { FoolPart.GetComponent<RectTransform>() };
            LayoutFool.m_Back = new RectTransform[] { Fool.GetComponent<RectTransform>() };
            LayoutFool.m_Objects = new GameObject[] { Fool, FoolPart };
            MoldInfo.m_CharacterLayoutTemplate = LayoutFool;

            GameObject Enemy = SaltsReseasoned.saltsAssetBundle.LoadAsset<GameObject>("Assets/Moldy/MoldEnemy.prefab");
            GameObject_EFE_Layout LayoutEnemy = Enemy.AddComponent<GameObject_EFE_Layout>();
            LayoutEnemy.m_Objects = new GameObject[] { Enemy };
            MoldInfo.m_EnemyLayoutTemplate = LayoutEnemy;

            MoldFE_SO MoldSO = ScriptableObject.CreateInstance<MoldFE_SO>();
            MoldSO._FieldID = FieldID;
            MoldSO._EffectInfo = MoldInfo;
            Object = MoldSO;
            if (LoadedDBsHandler.StatusFieldDB._StatusEffects.ContainsKey(FieldID)) LoadedDBsHandler.StatusFieldDB.FieldEffects[FieldID] = MoldSO;
            else LoadedDBsHandler.StatusFieldDB.AddNewFieldEffect(MoldSO);

            IntentInfoBasic intentinfo = new IntentInfoBasic();
            intentinfo._color = Color.white;
            intentinfo._sprite = ResourceLoader.LoadSprite("MoldIcon.png");
            if (LoadedDBsHandler.IntentDB.m_IntentBasicPool.ContainsKey(Intent)) LoadedDBsHandler.IntentDB.m_IntentBasicPool[Intent] = intentinfo;
            else LoadedDBsHandler.IntentDB.AddNewBasicIntent(Intent, intentinfo);
        }
        public static bool HasMoldOther(IUnit unit, int Slot)
        {
            if (unit.Size <= 1) return false;
            if (unit.IsUnitCharacter)
            {
                return false;
            }
            foreach (CombatSlot slot in CombatManager.Instance._stats.combatSlots.EnemySlots)
            {
                if (slot.Unit == unit && slot.SlotID != Slot)
                {
                    if (slot.ContainsFieldEffect(FieldID)) return true;
                }
            }
            return false;
        }
    }

    public class MoldFE_SO : FieldEffect_SO
    {
        public override bool IsPositive => false;
        public override void OnSlotEffectorTriggerAttached(FieldEffect_Holder holder)
        {
            CombatManager.Instance.AddObserver(holder.OnEventTriggered_04, StarlessPassiveAbility.Call.ToString(), holder.Effector);
        }
        public override void OnSlotEffectorTriggerDettached(FieldEffect_Holder holder)
        {
            CombatManager.Instance.RemoveObserver(holder.OnEventTriggered_04, StarlessPassiveAbility.Call.ToString(), holder.Effector);
        }
        public override void OnTriggerAttached(FieldEffect_Holder holder, IUnit caller)
        {
            CombatManager.Instance.AddObserver(holder.OnEventTriggered_03, TriggerCalls.OnHealed.ToString(), caller);
            CombatManager.Instance.AddObserver(holder.OnEventTriggered_03, TriggerCalls.OnDamaged.ToString(), caller);
            CombatManager.Instance.AddObserver(holder.OnEventTriggered_03, TriggerCalls.OnAbilityUsed.ToString(), caller);
        }
        public override void OnTriggerDettached(FieldEffect_Holder holder, IUnit caller)
        {
            CombatManager.Instance.RemoveObserver(holder.OnEventTriggered_03, TriggerCalls.OnHealed.ToString(), caller);
            CombatManager.Instance.RemoveObserver(holder.OnEventTriggered_03, TriggerCalls.OnDamaged.ToString(), caller);
            CombatManager.Instance.RemoveObserver(holder.OnEventTriggered_03, TriggerCalls.OnAbilityUsed.ToString(), caller);
        }
        public override void OnEventCall_01(FieldEffect_Holder holder, object sender, object args)
        {
            if (args is IntegerReference num) ReduceDurationbyAmount(holder, num.value);
            return;
            if (sender is IUnit caster)
            {
                CombatStats stats = CombatManager.Instance._stats;
                JumpAnimationInformation jumpInfo = stats.GenerateUnitJumpInformation(caster.ID, caster.IsUnitCharacter);
                string manaConsumedSound = stats.audioController.manaConsumedSound;
                stats.MainManaBar.ConsumeAmountMana(caster.HealthColor, 1, jumpInfo, manaConsumedSound);
            }
        }
        public void ConsumeHealthMana(object sender, object args)
        {
            if (sender is IUnit caster)
            {
                CombatManager.Instance.AddSubAction(new MoldConsumeManaSubAction(caster));
            }
        }
        public void ChangeHealthColor(object sender, object args)
        {
            if (sender is IUnit unit)
            {
                List<ManaColorSO> colors = new List<ManaColorSO>() { Pigments.Red, Pigments.Blue, Pigments.Yellow, Pigments.Purple, Pigments.Grey };
                if (unit is EnemyCombat enemy && !colors.Contains(enemy.Enemy.healthColor)) colors.Add(enemy.Enemy.healthColor);
                else if (unit is CharacterCombat chara && !colors.Contains(chara.Character.healthColor)) colors.Add(chara.Character.healthColor);
                if (colors.Contains(unit.HealthColor)) colors.Remove(unit.HealthColor);
                unit.ChangeHealthColor(colors.GetRandom());
            }
        }
        public override void OnEventCall_02(FieldEffect_Holder holder, object sender, object args)
        {
            if (sender is IUnit unit)
            {
                List<ManaColorSO> colors = new List<ManaColorSO>() { Pigments.Red, Pigments.Blue, Pigments.Yellow, Pigments.Purple, Pigments.Grey };
                if (unit is EnemyCombat enemy && !colors.Contains(enemy.Enemy.healthColor)) colors.Add(enemy.Enemy.healthColor);
                else if (unit is CharacterCombat chara && !colors.Contains(chara.Character.healthColor)) colors.Add(chara.Character.healthColor);
                if (colors.Contains(unit.HealthColor)) colors.Remove(unit.HealthColor);
                unit.ChangeHealthColor(colors.GetRandom());
            }
        }
        public override void OnEventCall_03(FieldEffect_Holder holder, object sender, object args)
        {
            ReduceDurationbyAmount(holder, 1);
        }
        public override void ReduceDuration(FieldEffect_Holder holder)
        {
            if (!CanReduceDuration) return;
            int contentMain = holder.m_ContentMain;
            holder.m_ContentMain = contentMain / 2;
            if (!TryRemoveFieldEffect(holder))
            {
                holder.Effector.FieldEffectValuesChanged(_FieldID, useSpecialSound: false, holder.m_ContentMain - contentMain);
            }
        }
        public void ReduceDurationbyAmount(FieldEffect_Holder holder, int amount)
        {
            int contentMain = holder.m_ContentMain;
            holder.m_ContentMain = contentMain - amount;
            if (!TryRemoveFieldEffect(holder))
            {
                holder.Effector.FieldEffectValuesChanged(_FieldID, useSpecialSound: false, holder.m_ContentMain - contentMain);
            }
        }

        public override void OnEventCall_04(FieldEffect_Holder holder, object sender, object args)
        {
            if (sender is CombatSlot caster)
            {
                CombatStats stats = CombatManager.Instance._stats;

                Vector3 startPosition = caster.IsCharacter ? stats.combatUI._characterZone._characterBackHolders[caster.SlotID].position : stats.combatUI._enemyZone._slots[caster.SlotID].SlotPosition;
                JumpAnimationInformation jumpInfo = new JumpAnimationInformation(caster.IsCharacter, startPosition);

                int num = 0;
                if (UnityEngine.Random.Range(0, 100) < 50)
                {
                    string manaConsumedSound = stats.audioController.manaConsumedSound;
                    num = stats.MainManaBar.ConsumeRandomMana(1, jumpInfo, manaConsumedSound);
                }
                if (num == 0)
                {
                    CombatManager.Instance.AddSubAction(new MoldGenerateSubAction(jumpInfo));
                }
            }
        }
    }
    public class MoldConsumeManaSubAction : CombatAction
    {
        public IUnit caster;
        public MoldConsumeManaSubAction(IUnit _caster)
        {
            caster = _caster;
        }
        public override IEnumerator Execute(CombatStats stats)
        {
            JumpAnimationInformation jumpInfo = stats.GenerateUnitJumpInformation(caster.ID, caster.IsUnitCharacter);
            string manaConsumedSound = stats.audioController.manaConsumedSound;
            stats.MainManaBar.ConsumeAmountMana(caster.HealthColor, 1, jumpInfo, manaConsumedSound);
            yield return null;
        }
    }
    public class MoldTriggerSubAction : CombatAction
    {
        public CombatSlot caster;
        public ManaColorSO _randomMana;
        public MoldTriggerSubAction(CombatSlot _caster)
        {
            caster = _caster;
            _randomMana = new List<ManaColorSO>() { Pigments.Red, Pigments.Blue, Pigments.Yellow, Pigments.Purple }.GetRandom();
        }
        public override IEnumerator Execute(CombatStats stats)
        {
            Vector3 startPosition = caster.IsCharacter ? stats.combatUI._characterZone._characterBackHolders[caster.SlotID].position : stats.combatUI._enemyZone._slots[caster.SlotID].SlotPosition;
            JumpAnimationInformation jumpInfo = new JumpAnimationInformation(caster.IsCharacter, startPosition);

            int num = 0;
            if (UnityEngine.Random.Range(0, 100) < 50)
            {
                string manaConsumedSound = stats.audioController.manaConsumedSound;
                num = stats.MainManaBar.ConsumeRandomMana(1, jumpInfo, manaConsumedSound);
            }
            if (num == 0)
            {
                stats.MainManaBar.AddManaAmount(_randomMana, 1, jumpInfo);
            }

            yield return null;
        }
    }
    public class MoldGenerateSubAction : CombatAction
    {
        public JumpAnimationInformation jump;
        public ManaColorSO _randomMana;
        public MoldGenerateSubAction(JumpAnimationInformation _jump)
        {
            jump = _jump;
            _randomMana = new List<ManaColorSO>() { Pigments.Red, Pigments.Blue, Pigments.Yellow, Pigments.Purple, Pigments.Red }.GetRandom();
        }
        public override IEnumerator Execute(CombatStats stats)
        {
            stats.MainManaBar.AddManaAmount(_randomMana, 1, jump);

            yield return null;
        }
    }
    public class ApplyMoldFieldEffect : FieldEffect_Apply_Effect
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            _Field = Mold.Object;
            if (Mold.Object == null || Mold.Object.Equals(null)) Debug.LogError("CALL \"Mold.Add();\" IN YOUR AWAKE");
            return base.PerformEffect(stats, caster, targets, areTargetSlots, entryVariable, out exitAmount);
        }
    }
}
