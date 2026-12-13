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
    public class LC_FragmentOfTheUniversePawn : LC_StandardEntityPawn
    {
        public CompFragmentOfTheUniverse CosmosComp => EntityComp as CompFragmentOfTheUniverse;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null) return;
            CompFragmentOfTheUniverse comp = CosmosComp;
            AnimationDef desired;
            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                desired = IsWanderingInRoom ? FragmentOfTheUniverseDefOf.Cosmos_Walk : FragmentOfTheUniverseDefOf.Cosmos_Contained_Idle;
            }
            else if (comp != null && comp.IsTransforming)
            {
                desired = FragmentOfTheUniverseDefOf.Cosmos_Transform;
            }
            else if (comp != null && comp.IsSingStarting)
            {
                desired = FragmentOfTheUniverseDefOf.Cosmos_Sing_Start;
            }
            else if (comp != null && comp.IsSinging)
            {
                desired = FragmentOfTheUniverseDefOf.Cosmos_Sing;
            }
            else if (comp != null && comp.IsAttacking)
            {
                desired = comp.MeleeClip;
            }
            else if (pather != null && pather.Moving)
            {
                desired = FragmentOfTheUniverseDefOf.Cosmos_Walk;
            }
            else
            {
                desired = FragmentOfTheUniverseDefOf.Cosmos_Breached_Idle;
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
            CompFragmentOfTheUniverse comp = CosmosComp;
            if (comp != null && comp.IsSingLocked && pather?.Moving == true)
            {
                pather.StopDead();
            }
            base.Tick();
            if (!Destroyed)
            {
                UpdateAnimation();
            }
        }
    }
}
