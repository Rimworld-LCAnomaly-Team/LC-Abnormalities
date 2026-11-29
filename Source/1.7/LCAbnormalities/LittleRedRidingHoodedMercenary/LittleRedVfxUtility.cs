using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>小红帽雇佣兵与赤红疤痕 VFX 生成辅助工具。</summary>
    public static class LittleRedVfxUtility
    {
        public static void SpawnSlash(Map map, Vector3 pos, float yawAngleDeg, float scale = 2.0f, bool flipSweep = false, bool berserk = false, int lifeTicks = 16, float spanRad = 2.55f)
        {
            if (map == null || LittleRedDefOf.LC_LittleRedSlashFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(LittleRedDefOf.LC_LittleRedSlashFX, cell, map) is Thing_LittleRedSlash slash)
            {
                slash.Initialize(pos, yawAngleDeg, scale, flipSweep, berserk, lifeTicks, spanRad);
            }
        }

        public static void SpawnShotgunCone(Map map, Vector3 muzzlePos, Vector3 dir, float length = 4.2f, float width = 2.1f, float spread = 0.58f, bool berserk = false, int lifeTicks = 15)
        {
            if (map == null || LittleRedDefOf.LC_LittleRedShotgunConeFX == null)
            {
                return;
            }

            IntVec3 cell = muzzlePos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(LittleRedDefOf.LC_LittleRedShotgunConeFX, cell, map) is Thing_LittleRedShotgunCone cone)
            {
                cone.Initialize(muzzlePos, dir, length, width, spread, berserk, lifeTicks);
            }
        }

        public static Thing_LittleRedHuntMark SpawnHuntMark(Map map, Pawn hunter, Pawn prey)
        {
            if (map == null || hunter == null || prey == null || !prey.Spawned || LittleRedDefOf.LC_LittleRedHuntMarkFX == null)
            {
                return null;
            }

            IntVec3 cell = prey.Position.ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return null;
            }

            if (GenSpawn.Spawn(LittleRedDefOf.LC_LittleRedHuntMarkFX, cell, map) is Thing_LittleRedHuntMark mark)
            {
                mark.Initialize(hunter, prey);
                return mark;
            }

            return null;
        }

        public static Thing_LittleRedThrownSickle SpawnThrownSickle(Map map, Pawn thrower, Vector3 startPos, Vector3 targetPos, float damage, bool isHired)
        {
            if (map == null || thrower == null || LittleRedDefOf.LC_LittleRedThrownSickleFX == null)
            {
                return null;
            }

            IntVec3 cell = startPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return null;
            }

            if (GenSpawn.Spawn(LittleRedDefOf.LC_LittleRedThrownSickleFX, cell, map) is Thing_LittleRedThrownSickle sickle)
            {
                sickle.Initialize(thrower, startPos, targetPos, damage, isHired);
                return sickle;
            }

            return null;
        }

        public static void SpawnImpactBurst(Map map, Vector3 pos, float scale = 1.15f, bool berserk = false)
        {
            if (map == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (LittleRedDefOf.LC_LittleRedImpactFX != null &&
                GenSpawn.Spawn(LittleRedDefOf.LC_LittleRedImpactFX, cell, map) is Thing_LittleRedImpactBurst burst)
            {
                burst.Initialize(pos, scale, berserk);
            }

            FleckMaker.ThrowMicroSparks(pos, map);
            if (berserk)
            {
                FleckMaker.ThrowDustPuffThick(pos, map, 1.15f, new Color(0.85f, 0.10f, 0.14f, 0.85f));
            }
        }

        public static float VectorToYawDeg(Vector3 dir)
        {
            if (dir.sqrMagnitude < 0.0001f)
            {
                return 0f;
            }

            return Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
        }
    }
}
