using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class LC_WarmHeartedWoodsmanPawn : LC_StandardEntityPawn
    {
        public CompWarmHeartedWoodsman WoodsmanComp => EntityComp as CompWarmHeartedWoodsman;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null) return;
            CompWarmHeartedWoodsman comp = WoodsmanComp;
            AnimationDef desired;
            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                desired = WarmHeartedWoodsmanDefOf.Woodsman_Room_Idle;
            }
            else if (comp != null && comp.IsEatingHeart)
            {
                desired = WarmHeartedWoodsmanDefOf.Woodsman_EatHeart;
            }
            else if (comp != null && comp.IsChopping)
            {
                desired = comp.UseFrenzyChopAnim
                    ? WarmHeartedWoodsmanDefOf.Woodsman_Attack_Frenzy
                    : WarmHeartedWoodsmanDefOf.Woodsman_Attack_Chop;
            }
            else if (comp != null && comp.IsAwakening)
            {
                desired = WarmHeartedWoodsmanDefOf.Woodsman_Room_Awaken;
            }
            else if (pather != null && pather.Moving)
            {
                desired = WarmHeartedWoodsmanDefOf.Woodsman_Escape_Walk;
            }
            else
            {
                desired = WarmHeartedWoodsmanDefOf.Woodsman_Escape_Idle;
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
