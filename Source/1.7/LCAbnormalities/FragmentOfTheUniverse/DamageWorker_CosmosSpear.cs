using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    /// <summary>E.G.O. 来自某处的碎片长枪专属伤害：慎重 < V 的持握者命中时有 10% 概率获得宇宙悟性精神护盾。</summary>
    public class DamageWorker_CosmosSpear : DamageWorker_FourColor
    {
        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            DamageResult result = base.Apply(dinfo, victim);
            if (result.totalDamageDealt <= 0f) return result;

            if (dinfo.Instigator is Pawn wielder && !wielder.Dead && FragmentOfTheUniverseDefOf.LC_CosmicEnlightenment != null)
            {
                CompPawnStatus status = wielder.GetComp<CompPawnStatus>();
                EPawnLevel prudence = status != null ? status.GetPawnStatusELevel(EPawnStatus.Prudence) : EPawnLevel.I;
                if (prudence < EPawnLevel.V && Rand.Chance(0.10f))
                {
                    GrantOrRefreshEnlightenment(wielder);
                }
            }
            return result;
        }

        public static void GrantOrRefreshEnlightenment(Pawn target)
        {
            if (target == null || target.Dead || FragmentOfTheUniverseDefOf.LC_CosmicEnlightenment == null) return;
            Hediff h = LCAbnormalitiesHelper.ApplyOrRefreshHediff(target, FragmentOfTheUniverseDefOf.LC_CosmicEnlightenment, 1f);
            HediffComp_CosmicEnlightenment comp = h?.TryGetComp<HediffComp_CosmicEnlightenment>();
            comp?.RefreshShield();
            if (target.Spawned && target.Map != null && target.DrawPos.ShouldSpawnMotesAt(target.Map))
            {
                FragmentOfTheUniverseVfxUtility.SpawnSongWave(target.Map, target.DrawPos, 1.8f, 22);
                MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 0.55f), target.Map,
                    "LC_Cosmos_EnlightenmentFloat".Translate(), new Color(0.76f, 0.56f, 1.0f), 2.0f);
            }
        }
    }
}
