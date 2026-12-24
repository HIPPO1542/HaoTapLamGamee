using System;
using UnityEngine;

namespace MaPhap.Core
{
    [Serializable, Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class CompanionRules
    {
        public string[] names, basic, ultimate, active, passive;
        public int[] low, high, caps, group, levels, scale, gain, fusion, transfer, limit, auto, gear, bones;
        public int[] forgeGold,chance,stone,gold,multiplier,reward;
        public int[] first, last, cd, specialCd, cost, skills, burst, food;
        public long[] power;
        public int pkDamage,pkHeal,pkShield,pkControl,pkShare,pkTrait;
        public int duration,cooldown,revive,aggro,leash,normalCd,skillCost,fusionCost;
        private static CompanionRules _data;
        public static CompanionRules Data => _data ??= JsonUtility.FromJson<CompanionRules>(Resources.Load<TextAsset>("Companions").text);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => _data=null;
    }
}
