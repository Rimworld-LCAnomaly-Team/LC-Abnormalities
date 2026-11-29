using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>驱动「魔弹齐射」双翼厄运魔门开启（tick 14）与交叉诅咒光束齐射（tick 28）的纯逻辑实体。</summary>
    public class Thing_MagicBulletSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private Vector3 aimDir = Vector3.right;
        private Vector3 leftPortalPos;
        private Vector3 rightPortalPos;
        private FloatRange portalDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool portalsOpened;
        private bool beamsFired;
        private bool initialized;

        private const int PortalOpenTick = 14;
        private const int BeamFireTick = 28;
        private const int TotalDurationTicks = 88;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            Vector3 initialDir,
            FloatRange portalDamage,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            aimDir = initialDir.sqrMagnitude > 0.001f ? initialDir.Yto0().normalized : Vector3.right;
            portalDmgRange = portalDamage;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            portalsOpened = false;
            beamsFired = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != MagicBulletWeaponAnimHandler.WeaponDefName)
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

            if (!portalsOpened && ageTicks >= PortalOpenTick)
            {
                portalsOpened = true;
                OpenFlankingPortals();
            }

            if (!beamsFired && ageTicks >= BeamFireTick)
            {
                beamsFired = true;
                FireConvergingCursedBeams();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void OpenFlankingPortals()
        {
            if (Map == null)
            {
                return;
            }

            Vector3 perp = new Vector3(-aimDir.z, 0f, aimDir.x);
            leftPortalPos = ClampToMap(anchorPos - aimDir * 2.8f + perp * 4.8f);
            rightPortalPos = ClampToMap(anchorPos - aimDir * 2.8f - perp * 4.8f);

            Vector3 dirL = (anchorPos - leftPortalPos).Yto0();
            dirL = dirL.sqrMagnitude > 0.001f ? dirL.normalized : aimDir;
            Vector3 dirR = (anchorPos - rightPortalPos).Yto0();
            dirR = dirR.sqrMagnitude > 0.001f ? dirR.normalized : aimDir;

            MagicBulletVfxUtility.SpawnPortal(Map, leftPortalPos, dirL, scale: 1.05f, charging: true, cursedSeventh: true);
            MagicBulletVfxUtility.SpawnPortal(Map, rightPortalPos, dirR, scale: 1.05f, charging: true, cursedSeventh: true);

            TargetInfo loc = new TargetInfo(anchorPos.ToIntVec3().ClampInsideMap(Map), Map);
            DerFreischutzDefOf.LC_DerFreischutz_CursedCreate?.PlayOneShot(loc);
            DerFreischutzDefOf.LC_DerFreischutz_Portal?.PlayOneShot(loc);
        }

        private void FireConvergingCursedBeams()
        {
            if (Map == null)
            {
                return;
            }

            Vector3 dirL = (anchorPos - leftPortalPos).Yto0();
            dirL = dirL.sqrMagnitude > 0.001f ? dirL.normalized : aimDir;
            Vector3 dirR = (anchorPos - rightPortalPos).Yto0();
            dirR = dirR.sqrMagnitude > 0.001f ? dirR.normalized : aimDir;

            float spanL = (anchorPos - leftPortalPos).magnitude + 5.5f;
            float spanR = (anchorPos - rightPortalPos).magnitude + 5.5f;
            Vector3 endL = CompAbilityEffect_MagicBulletBarrage.ComputeMapBoundedEndPoint(Map, leftPortalPos, dirL, spanL);
            Vector3 endR = CompAbilityEffect_MagicBulletBarrage.ComputeMapBoundedEndPoint(Map, rightPortalPos, dirR, spanR);

            TargetInfo loc = new TargetInfo(anchorPos.ToIntVec3().ClampInsideMap(Map), Map);
            DerFreischutzDefOf.LC_DerFreischutz_Shoot?.PlayOneShot(loc);
            DerFreischutzDefOf.LC_DerFreischutz_Bullet?.PlayOneShot(loc);

            CompAbilityEffect_MagicBulletBarrage.FireAllySafePiercingBeam(
                Map, caster, primaryTarget, leftPortalPos, endL,
                beamWidth: 0.64f, corridorWidth: 1.05f, dmgRange: portalDmgRange, armorPen: armorPen, weaponDef: weaponDef, cursedSeventh: true, stunTicks: 45);
            CompAbilityEffect_MagicBulletBarrage.FireAllySafePiercingBeam(
                Map, caster, primaryTarget, rightPortalPos, endR,
                beamWidth: 0.64f, corridorWidth: 1.05f, dmgRange: portalDmgRange, armorPen: armorPen, weaponDef: weaponDef, cursedSeventh: true, stunTicks: 45);
        }

        private Vector3 ClampToMap(Vector3 pos)
        {
            if (Map == null)
            {
                return pos.Yto0();
            }

            return new Vector3(
                Mathf.Clamp(pos.x, 0.8f, Map.Size.x - 0.8f),
                0f,
                Mathf.Clamp(pos.z, 0.8f, Map.Size.z - 0.8f));
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
