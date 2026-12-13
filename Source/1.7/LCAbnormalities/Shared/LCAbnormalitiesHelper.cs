using System.Collections.Generic;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>Phase 1–2 异想体共用的治疗、精神恢复、音频播报、索敌与化蛋工具方法。</summary>
    public static class LCAbnormalitiesHelper
    {
        public static void HealInjuries(Pawn pawn, float totalAmount)
        {
            if (pawn == null || pawn.Dead || totalAmount <= 0f || pawn.health?.hediffSet == null)
            {
                return;
            }

            float remaining = totalAmount;
            List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
            for (int i = hediffs.Count - 1; i >= 0 && remaining > 0.01f; i--)
            {
                if (hediffs[i] is Hediff_Injury injury && injury.CanHealNaturally())
                {
                    float heal = Mathf.Min(remaining, injury.Severity);
                    injury.Heal(heal);
                    remaining -= heal;
                }
            }
        }

        public static void RestoreMentalHealth(Pawn pawn, float spFractionRestore, float moodBoost = 0f)
        {
            if (pawn == null || pawn.Dead || pawn.health?.hediffSet == null)
            {
                return;
            }

            if (spFractionRestore > 0f && LCAnomalyCore.Defs.HediffDefOf.LC_MentalDamage != null)
            {
                Hediff mentalDamage = pawn.health.hediffSet.GetFirstHediffOfDef(LCAnomalyCore.Defs.HediffDefOf.LC_MentalDamage);
                if (mentalDamage != null)
                {
                    mentalDamage.Severity -= spFractionRestore;
                    if (mentalDamage.Severity <= 0.0001f)
                    {
                        pawn.health.RemoveHediff(mentalDamage);
                        if (pawn.InMentalState && pawn.MentalState != null)
                        {
                            pawn.MentalState.RecoverFromState();
                        }
                    }
                }
            }

            if (moodBoost > 0f && pawn.needs?.mood != null)
            {
                pawn.needs.mood.CurLevel = Mathf.Clamp01(pawn.needs.mood.CurLevel + moodBoost);
            }
        }

        public static Hediff ApplyOrRefreshHediff(Pawn pawn, HediffDef def, float severity = 1f)
        {
            if (pawn == null || pawn.Dead || def == null || pawn.health?.hediffSet == null)
            {
                return null;
            }

            Hediff existing = pawn.health.hediffSet.GetFirstHediffOfDef(def);
            if (existing != null)
            {
                existing.Severity = severity;
                return existing;
            }

            Hediff created = HediffMaker.MakeHediff(def, pawn);
            created.Severity = severity;
            pawn.health.AddHediff(created);
            return created;
        }

        public static void PlaySoundAt(SoundDef sound, Thing source)
        {
            if (sound == null || source == null)
            {
                return;
            }

            Map map = source.MapHeld;
            IntVec3 pos = source.PositionHeld;
            if (map != null && pos.InBounds(map))
            {
                Verse.Sound.SoundStarter.PlayOneShot(sound, new TargetInfo(pos, map));
            }
        }

        public static Pawn FindNearestHumanlike(Map map, IntVec3 origin, float maxDist = 9999f, System.Predicate<Pawn> extra = null)
        {
            if (map?.mapPawns?.AllPawnsSpawned == null || !origin.IsValid)
            {
                return null;
            }

            Pawn best = null;
            float bestDistSq = maxDist >= 9000f ? float.MaxValue : maxDist * maxDist;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn candidate = pawns[i];
                if (candidate == null || candidate.Dead || candidate.Downed || !candidate.Spawned)
                {
                    continue;
                }

                if (!(candidate.RaceProps?.Humanlike ?? false))
                {
                    continue;
                }

                if (extra != null && !extra(candidate))
                {
                    continue;
                }

                float dSq = (candidate.Position - origin).LengthHorizontalSquared;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    best = candidate;
                }
            }

            return best;
        }

        public static void ReturnEntityToEgg(Pawn entity, ThingDef eggDef, int bioSignature)
        {
            if (entity == null || entity.Destroyed)
            {
                return;
            }

            Map map = entity.MapHeld;
            IntVec3 pos = entity.PositionHeld;
            bool skipEgg = entity.TryGetComp<CompAbnormality>()?.suppressEggOnDeath == true;
            if (skipEgg)
            {
                if (map != null && pos.InBounds(map))
                {
                    AbnormalityUtility.Burst(pos, map, 1.4f);
                }
                entity.Destroy(DestroyMode.Vanish);
                return;
            }

            if (eggDef != null && map != null && pos.InBounds(map))
            {
                Thing egg = ThingMaker.MakeThing(eggDef);
                AbnormalityUtility.TransferSignature(egg, bioSignature);
                LCAnomalyCore.Util.AbnormalityUtility.TryPlaceReturnedEgg(egg, pos, map);
            }

            entity.Destroy(DestroyMode.Vanish);
        }

        public static void GiveOrDropApparel(Pawn pawn, ThingDef apparelDef)
        {
            if (pawn == null || pawn.Dead || apparelDef == null)
            {
                return;
            }

            if (!(ThingMaker.MakeThing(apparelDef) is Apparel apparel))
            {
                return;
            }

            if (pawn.apparel != null && ApparelUtility.HasPartsToWear(pawn, apparelDef))
            {
                for (int i = pawn.apparel.WornApparel.Count - 1; i >= 0; i--)
                {
                    Apparel worn = pawn.apparel.WornApparel[i];
                    if (worn != null && !ApparelUtility.CanWearTogether(worn.def, apparelDef, pawn.RaceProps.body))
                    {
                        if (pawn.MapHeld != null)
                        {
                            GenPlace.TryPlaceThing(apparel, pawn.PositionHeld, pawn.MapHeld, ThingPlaceMode.Near);
                        }
                        return;
                    }
                }

                pawn.apparel.Wear(apparel, dropReplacedApparel: false, locked: false);
                return;
            }

            if (pawn.MapHeld != null)
            {
                GenPlace.TryPlaceThing(apparel, pawn.PositionHeld, pawn.MapHeld, ThingPlaceMode.Near);
            }
        }
    }
}
