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
    /// <summary>宇宙悟性护盾组件：吸收至多 50 点 WHITE / BLACK 精神侵蚀伤害。</summary>
    public class HediffComp_CosmicEnlightenment : HediffComp, ILCPawnDamageInterceptor
    {
        private float remainingShield = -1f;

        public HediffCompProperties_CosmicEnlightenment Props => (HediffCompProperties_CosmicEnlightenment)props;

        public float RemainingShield
        {
            get
            {
                if (remainingShield < 0f) remainingShield = Props.maxShield;
                return remainingShield;
            }
        }

        public override void CompPostMake()
        {
            base.CompPostMake();
            remainingShield = Props.maxShield;
        }

        public void RefreshShield()
        {
            remainingShield = Props.maxShield;
            HediffComp_Disappears disappears = parent?.TryGetComp<HediffComp_Disappears>();
            if (disappears != null)
            {
                disappears.ticksToDisappear = disappears.Props.disappearsAfterTicks.max;
            }
        }

        public override string CompLabelInBracketsExtra => $"{Mathf.CeilToInt(RemainingShield)}/{Mathf.CeilToInt(Props.maxShield)}";

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref remainingShield, "lcCosmicEnlightenmentShield", Props?.maxShield ?? 50f);
        }

        public bool TryInterceptDamage(Pawn pawn, ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = false;
            if (pawn == null || dinfo.Amount <= 0f || RemainingShield <= 0f) return false;
            if (!MatchesCosmicColor(dinfo.Def)) return false;

            float incoming = dinfo.Amount;
            if (RemainingShield >= incoming)
            {
                remainingShield -= incoming;
                absorbed = true;
                PlayFeedback(pawn, remainingShield <= 0.01f);
                if (remainingShield <= 0.01f) pawn.health?.RemoveHediff(parent);
                return true;
            }

            float leftover = incoming - remainingShield;
            remainingShield = 0f;
            dinfo.SetAmount(leftover);
            PlayFeedback(pawn, true);
            pawn.health?.RemoveHediff(parent);
            return false;
        }

        private static bool MatchesCosmicColor(DamageDef damageDef)
        {
            if (damageDef == null) return false;
            FourColorDamageExtension ext = damageDef.GetModExtension<FourColorDamageExtension>();
            if (ext != null)
            {
                return ext.damageType == FourColorDamageType.White || ext.damageType == FourColorDamageType.Black;
            }
            return damageDef == RimWorld.DamageDefOf.Psychic
                || damageDef == LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage
                || damageDef == LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage;
        }

        private static void PlayFeedback(Pawn pawn, bool broken)
        {
            if (pawn == null || !pawn.Spawned || pawn.Map == null) return;
            SoundDef snd = DefDatabase<SoundDef>.GetNamedSilentFail(broken ? "LC_Sound_ShieldBroken" : "LC_Sound_ShieldHit");
            snd?.PlayOneShot(new TargetInfo(pawn.Position, pawn.Map));
            FleckMaker.ThrowMicroSparks(pawn.DrawPos, pawn.Map);
        }
    }
}
