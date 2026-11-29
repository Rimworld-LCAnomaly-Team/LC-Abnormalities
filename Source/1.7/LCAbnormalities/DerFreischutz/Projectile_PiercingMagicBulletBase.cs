using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>
    /// 魔弹通用直线全穿投射物基类：强制关闭单次命中拦截，隐藏裸子弹贴图并由自定义 GLSL 贯穿光束与双层符文传送门驱动视觉表现，
    /// 沿 RimWorld 1.7 TickInterval 轨迹清扫沿途所有存活单位（敌我不分），命中单位时触发蓝黑贯穿爆裂特效。
    /// </summary>
    public class Projectile_PiercingMagicBulletBase : Projectile
    {
        private readonly HashSet<int> hitIds = new HashSet<int>();
        private Thing_MagicBulletBeam linkedBeam;
        private Vector3 shotDir = Vector3.right;
        private bool playedBulletResonance;
        private bool hasExactDestinationOverride;
        private Vector3 exactDestinationOverride;
        protected bool isCursedSeventhShot;
        protected float configuredBeamWidth = 0.55f;
        protected bool spawnOriginPortalOnLaunch = true;

        public void ConfigureShotVisuals(bool isCursedSeventh, float beamWidth, bool spawnOriginPortal)
        {
            isCursedSeventhShot = isCursedSeventh;
            configuredBeamWidth = beamWidth;
            spawnOriginPortalOnLaunch = spawnOriginPortal;
        }

        public void SetExactDestination(Vector3 exactDest)
        {
            exactDestinationOverride = exactDest.Yto0();
            hasExactDestinationOverride = true;
        }

        /// <summary>沿精确方向射线解析求取地图边界（或最大射程）内的无量化浮点终点。</summary>
        public static Vector3 ComputeMapBoundedEndPoint(Map map, Vector3 start, Vector3 dir, float maxRange)
        {
            Vector3 s = start.Yto0();
            Vector3 d = dir.Yto0();
            if (d.sqrMagnitude < 1e-6f)
            {
                d = Vector3.right;
            }
            else
            {
                d.Normalize();
            }

            float minX = 0.08f;
            float maxX = Mathf.Max(minX, map.Size.x - 0.08f);
            float minZ = 0.08f;
            float maxZ = Mathf.Max(minZ, map.Size.z - 0.08f);

            float tMax = maxRange > 0f ? maxRange : (map.Size.x + map.Size.z + 16f);
            if (d.x > 1e-5f)
            {
                tMax = Mathf.Min(tMax, (maxX - s.x) / d.x);
            }
            else if (d.x < -1e-5f)
            {
                tMax = Mathf.Min(tMax, (minX - s.x) / d.x);
            }

            if (d.z > 1e-5f)
            {
                tMax = Mathf.Min(tMax, (maxZ - s.z) / d.z);
            }
            else if (d.z < -1e-5f)
            {
                tMax = Mathf.Min(tMax, (minZ - s.z) / d.z);
            }

            tMax = Mathf.Max(0.25f, tMax);
            Vector3 end = s + d * tMax;
            end.x = Mathf.Clamp(end.x, minX, maxX);
            end.z = Mathf.Clamp(end.z, minZ, maxZ);
            end.y = 0f;
            return end;
        }

        public override void Launch(
            Thing launcher,
            Vector3 origin,
            LocalTargetInfo usedTarget,
            LocalTargetInfo intendedTarget,
            ProjectileHitFlags hitFlags,
            bool preventFriendlyFire = false,
            Thing equipment = null,
            ThingDef targetCoverDef = null)
        {
            hitIds.Clear();
            playedBulletResonance = false;
            base.Launch(launcher, origin, usedTarget, intendedTarget, ProjectileHitFlags.None, false, equipment, targetCoverDef);

            // Eliminate vanilla Projectile.Launch's Gen.RandomHorizontalVector(0.3f) scatter and IntVec3 truncation
            destination = hasExactDestinationOverride
                ? exactDestinationOverride
                : usedTarget.CenterVector3.Yto0();
            ticksToImpact = Mathf.Max(1, Mathf.CeilToInt(StartingTicksToImpact));
            lifetime = ticksToImpact;

            Map map = Map ?? launcher?.MapHeld;
            if (map != null)
            {
                Vector3 delta = (destination - this.origin).Yto0();
                shotDir = delta.sqrMagnitude > 0.001f ? delta.normalized : Vector3.right;
                float speed = def?.projectile?.speed ?? 180f;

                if (spawnOriginPortalOnLaunch)
                {
                    MagicBulletVfxUtility.SpawnPortal(map, this.origin + shotDir * 0.40f, shotDir, configuredBeamWidth * 1.45f, charging: false, cursedSeventh: isCursedSeventhShot);
                }

                linkedBeam = MagicBulletVfxUtility.SpawnBeam(map, this.origin, destination, configuredBeamWidth, speed, isCursedSeventhShot);
            }
        }

        /// <summary>禁用默认裸子弹贴图绘制，改由自定义着色器贯穿光束与弹头锋芒统一呈现。</summary>
        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            // Intentionally handled by Thing_MagicBulletBeam for authentic Lobotomy Corp piercing lance VFX.
        }

        protected override void TickInterval(int delta)
        {
            Vector3 prev = ExactPosition;
            Map map = Map;

            base.TickInterval(delta);

            if (linkedBeam != null && !linkedBeam.Destroyed)
            {
                linkedBeam.SyncHeadPosition(!Destroyed ? ExactPosition : destination);
            }

            if (map == null || !prev.InBounds(map))
            {
                return;
            }

            Vector3 curr = !Destroyed ? ExactPosition : destination;
            SweepSegment(map, prev, curr);
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            if (linkedBeam != null && !linkedBeam.Destroyed)
            {
                linkedBeam.NotifyReachedEnd();
            }

            if (map != null && Position.InBounds(map) && !blockedByShield)
            {
                SweepCell(map, Position);
                Color dustCol = isCursedSeventhShot
                    ? new Color(0.28f, 0.14f, 0.52f)
                    : new Color(0.12f, 0.28f, 0.56f);
                FleckMaker.ThrowDustPuffThick(ExactPosition, map, 0.60f, dustCol);
            }
            base.Impact(hitThing, blockedByShield);
        }

        private void SweepSegment(Map map, Vector3 p0, Vector3 p1)
        {
            Vector3 a = p0.Yto0();
            Vector3 b = (p1.InBounds(map) ? p1 : p0).Yto0();
            Vector3 seg = b - a;
            float len = seg.magnitude;

            IntVec3 lastCell = IntVec3.Invalid;
            int steps = Mathf.Max(1, Mathf.CeilToInt(len / 0.35f));
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                IntVec3 cell = (a + seg * t).ToIntVec3().ClampInsideMap(map);
                if (cell != lastCell)
                {
                    lastCell = cell;
                    SweepCell(map, cell);
                }
            }

            // Ensure a moving intended Pawn whose visual DrawPos crosses the exact beam never slips between Position & DrawPos
            if (intendedTarget.HasThing && intendedTarget.Thing is Pawn intendedPawn &&
                intendedPawn != launcher && intendedPawn.Spawned && !intendedPawn.Dead &&
                !hitIds.Contains(intendedPawn.thingIDNumber))
            {
                Vector3 pawnPos = intendedPawn.DrawPos.Yto0();
                float projT = len > 1e-4f ? Mathf.Clamp01(Vector3.Dot(pawnPos - a, seg) / (len * len)) : 0f;
                Vector3 closest = a + seg * projT;
                if ((pawnPos - closest).sqrMagnitude <= 0.65f * 0.65f)
                {
                    ApplyPiercingHit(map, intendedPawn, intendedPawn.Position.ClampInsideMap(map));
                }
            }
        }

        private void SweepCell(Map map, IntVec3 cell)
        {
            List<Thing> things = cell.GetThingList(map);
            if (things == null || things.Count == 0)
            {
                return;
            }

            List<Pawn> victims = null;
            for (int i = 0; i < things.Count; i++)
            {
                if (things[i] is Pawn p && p != launcher && !p.Dead && !hitIds.Contains(p.thingIDNumber))
                {
                    victims ??= new List<Pawn>();
                    victims.Add(p);
                }
            }

            if (victims == null)
            {
                return;
            }

            for (int i = 0; i < victims.Count; i++)
            {
                Pawn target = victims[i];
                if (target.Destroyed || target.Dead)
                {
                    continue;
                }

                ApplyPiercingHit(map, target, cell);
            }
        }

        private void ApplyPiercingHit(Map map, Pawn target, IntVec3 cell)
        {
            if (target == null || target.Destroyed || target.Dead || !hitIds.Add(target.thingIDNumber))
            {
                return;
            }

            DamageDef damDef = DamageDef ?? LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage;
            TargetInfo hitLoc = new TargetInfo(cell, map);
            if (DerFreischutzDefOf.LC_DerFreischutz_PierceHit != null)
            {
                DerFreischutzDefOf.LC_DerFreischutz_PierceHit.PlayOneShot(hitLoc);
            }
            if (!playedBulletResonance && DerFreischutzDefOf.LC_DerFreischutz_Bullet != null)
            {
                playedBulletResonance = true;
                DerFreischutzDefOf.LC_DerFreischutz_Bullet.PlayOneShot(hitLoc);
            }

            MagicBulletVfxUtility.SpawnHitBurst(map, target.DrawPos, shotDir, configuredBeamWidth * 0.92f, isCursedSeventhShot);
            target.TakeDamage(new DamageInfo(damDef, DamageAmount, ArmorPenetration, ExactRotation.eulerAngles.y, launcher, weapon: equipmentDef));
        }
    }
}
