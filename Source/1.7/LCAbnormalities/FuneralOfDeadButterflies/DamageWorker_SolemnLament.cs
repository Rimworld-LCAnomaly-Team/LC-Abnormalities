using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>圣宣 WAW 级双枪专属伤害处理器：同时结算白伤与黑伤双重判定。</summary>
    public class DamageWorker_SolemnLament : LCAnomalyCore.DamageWorker.DamageWorker_FourColor
    {
        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);
            if (victim != null && !victim.Destroyed && !(victim is Pawn vp && vp.Dead))
            {
                float secondary = Mathf.Max(4f, dinfo.Amount);
                DamageInfo blackHit = new DamageInfo(
                    LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage,
                    secondary,
                    dinfo.ArmorPenetrationInt,
                    dinfo.Angle,
                    dinfo.Instigator,
                    weapon: dinfo.Weapon);
                victim.TakeDamage(blackHit);
            }

            return result;
        }
    }
}
