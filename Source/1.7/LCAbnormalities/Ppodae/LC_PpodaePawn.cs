using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Ppodae
{
    public class LC_PpodaePawn : LC_StandardEntityPawn
    {
        public CompPpodae PpodaeComp => EntityComp as CompPpodae;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null) return;
            CompPpodae comp = PpodaeComp;
            AnimationDef desired;
            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                if (comp != null && comp.IsEating) desired = PpodaeDefOf.Ppodae_Puppy_Eat;
                else if (comp != null && comp.IsBarking) desired = PpodaeDefOf.Ppodae_Puppy_Bark;
                else desired = PpodaeDefOf.Ppodae_Puppy_Idle;
            }
            else if (comp != null && comp.IsFrenzyAttacking)
            {
                desired = PpodaeDefOf.Ppodae_Frenzy_Attack;
            }
            else if (pather != null && pather.Moving)
            {
                desired = PpodaeDefOf.Ppodae_Frenzy_Walk;
            }
            else
            {
                desired = PpodaeDefOf.Ppodae_Frenzy_Idle;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            UpdateAnimation(force: true);
        }

        public override void TickHolded()
        {
            base.TickHolded();
            UpdateAnimation();
        }

        protected override void Tick()
        {
            base.Tick();
            if (!Destroyed)
            {
                UpdateAnimation();
            }
        }
    }
}
