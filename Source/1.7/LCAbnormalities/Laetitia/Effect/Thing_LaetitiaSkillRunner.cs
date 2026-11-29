using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>驱动「送出礼物」第 2 拍（第 16 tick）强化心蕾追击射击的纯逻辑实体。</summary>
    public class Thing_LaetitiaSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool beat2Fired;
        private bool initialized;

        private const int Beat2Tick = 16;
        private const int TotalDurationTicks = 70;

        public void Initialize(Pawn casterPawn, Pawn targetPawn, Vector3 initialAnchor, ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            weaponDef = weapon;
            ageTicks = 0;
            beat2Fired = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != LaetitiaWeaponAnimHandler.WeaponDefName)
            {
                Destroy();
                return;
            }

            ageTicks++;

            if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed && primaryTarget.Spawned && primaryTarget.Map == Map)
            {
                anchorPos = primaryTarget.DrawPos.Yto0();
                EgoWeaponAnimationManager.UpdateAimAngle(caster, EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos));
            }

            if (!beat2Fired && ageTicks >= Beat2Tick)
            {
                beat2Fired = true;
                ExecuteBeat2();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void ExecuteBeat2()
        {
            if (Map == null)
            {
                return;
            }

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 dir = (anchorPos - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            SoundDef shotSound = DefDatabase<SoundDef>.GetNamedSilentFail("Shot_Rifle_EgoBase");
            shotSound?.PlayOneShot(new TargetInfo(caster.PositionHeld, Map));

            LaetitiaVfxUtility.SpawnRibbonTracer(Map, cPos + dir * 0.65f, anchorPos, empowered: true);
            LaetitiaVfxUtility.SpawnHeartBloom(Map, anchorPos, scale: 1.85f, lifeTicks: 18);

            if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed)
            {
                float dmg = Rand.Range(18f, 24f);
                float yaw = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
                primaryTarget.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage, dmg, 0.45f, yaw, caster, weapon: weaponDef));

                if (!primaryTarget.Dead && !primaryTarget.Destroyed && Laetitia.Def.HediffDefOf.LaetitiaGiftAggresive != null)
                {
                    Hediff gift = primaryTarget.health?.GetOrAddHediff(Laetitia.Def.HediffDefOf.LaetitiaGiftAggresive);
                    if (gift != null)
                    {
                        gift.Severity = 1f;
                        gift.TryGetComp<HediffComp_LaetitiaGiftAggresive>()?.MarkFromEgoWeapon(caster);
                    }
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
