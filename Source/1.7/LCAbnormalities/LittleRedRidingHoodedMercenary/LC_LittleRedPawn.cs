using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    public class LC_LittleRedPawn : LC_StandardEntityPawn, ILCMeleeAnimation, ILCDirectRangedAttack
    {
        private bool facingLeft;

        public float RangedAttackRange(Thing target) => Position.DistanceTo(target.Position) > 2.6f ? RedComp?.PropsRed.shotgunRange ?? 0f : 0f;

        public CompLittleRedRidingHoodedMercenary RedComp => EntityComp as CompLittleRedRidingHoodedMercenary;

        public bool IsFacingLeft => facingLeft;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            UpdateAnimation(force: true);
        }

        public void UpdateFacingFromMotionOrTarget(Pawn target)
        {
            if (IsHeldOnPlatform)
            {
                facingLeft = false;
                return;
            }

            if (target != null && target.Spawned && target.Map == Map)
            {
                float dx = target.DrawPos.x - DrawPos.x;
                if (Mathf.Abs(dx) > 0.15f)
                {
                    facingLeft = dx < 0f;
                    return;
                }
            }

            if (pather != null && pather.Moving && pather.nextCell.IsValid)
            {
                int dxCell = pather.nextCell.x - Position.x;
                if (dxCell != 0)
                {
                    facingLeft = dxCell < 0;
                    return;
                }
            }

            if (Rotation == Rot4.West)
            {
                facingLeft = true;
            }
            else if (Rotation == Rot4.East)
            {
                facingLeft = false;
            }
        }

        public bool TryPlayMeleeAnimation(Thing target)
        {
            if (IsHeldOnPlatform || LCComp?.Escaped != true) return false;
            if (RedComp.CurrentAction != LittleRedActionState.None) return true;
            UpdateFacingFromMotionOrTarget(target as Pawn);
            return TryPlayMeleePose(LittleRedDefOf.LittleRed_AttackAxe);
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompLittleRedRidingHoodedMercenary comp = RedComp;
            AnimationDef desired;

            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                desired = LittleRedDefOf.LittleRed_ContainedIdle;
            }
            else if (comp != null && comp.CurrentAction != LittleRedActionState.None)
            {
                switch (comp.CurrentAction)
                {
                    case LittleRedActionState.DashAttack:
                        desired = LittleRedDefOf.LittleRed_DashAttack;
                        break;
                    case LittleRedActionState.AttackAxe:
                        desired = LittleRedDefOf.LittleRed_AttackAxe;
                        break;
                    case LittleRedActionState.AttackAxePower:
                        desired = LittleRedDefOf.LittleRed_AttackAxePower;
                        break;
                    case LittleRedActionState.AttackAxeThrow:
                        desired = LittleRedDefOf.LittleRed_AttackAxeThrow;
                        break;
                    case LittleRedActionState.AttackGun:
                        desired = LittleRedDefOf.LittleRed_AttackGun;
                        break;
                    case LittleRedActionState.AttackGunMove:
                        desired = LittleRedDefOf.LittleRed_AttackGunMove;
                        break;
                    default:
                        desired = LittleRedDefOf.LittleRed_CombatIdle;
                        break;
                }
            }
            else if (IsPlayingMeleePose)
            {
                return;
            }
            else
            {
                bool isMoving = Spawned && pather?.Moving == true;
                desired = isMoving
                    ? LittleRedDefOf.LittleRed_Dash
                    : LittleRedDefOf.LittleRed_CombatIdle;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos())
            {
                yield return g;
            }

            if (Spawned && !Dead && RedComp != null && RedComp.IsHired)
            {
                yield return new Command_Action
                {
                    defaultLabel = "LC_LittleRed_RecallLabel".Translate(),
                    defaultDesc = "LC_LittleRed_RecallDesc".Translate(),
                    icon = ContentFinder<Texture2D>.Get("UI/CodexEntries/LittleRedRidingHoodedMercenary", reportFailure: false) ?? BaseContent.BadTex,
                    action = () => RedComp.RecallFromHunt()
                };
            }
        }
    }
}
