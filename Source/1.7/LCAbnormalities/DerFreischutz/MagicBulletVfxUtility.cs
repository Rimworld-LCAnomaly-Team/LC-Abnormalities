using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>魔弹 VFX 生成辅助工具。</summary>
    public static class MagicBulletVfxUtility
    {
        public static Thing_MagicBulletBeam SpawnBeam(Map map, Vector3 start, Vector3 end, float width, float speedCellsPerSec, bool cursedSeventh = false)
        {
            if (map == null || DerFreischutzDefOf.LC_MagicBulletBeamFX == null)
            {
                return null;
            }

            IntVec3 anchor = start.ToIntVec3().ClampInsideMap(map);
            Thing_MagicBulletBeam beam = (Thing_MagicBulletBeam)GenSpawn.Spawn(DerFreischutzDefOf.LC_MagicBulletBeamFX, anchor, map);
            beam.Initialize(start, end, width, speedCellsPerSec, cursedSeventh);
            return beam;
        }

        public static Thing_MagicBulletPortal SpawnPortal(Map map, Vector3 pos, Vector3 dir, float scale, bool charging, bool cursedSeventh = false)
        {
            if (map == null || DerFreischutzDefOf.LC_MagicBulletPortalFX == null)
            {
                return null;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            Thing_MagicBulletPortal portal = (Thing_MagicBulletPortal)GenSpawn.Spawn(DerFreischutzDefOf.LC_MagicBulletPortalFX, anchor, map);
            portal.InitializeStatic(pos, dir, scale, charging, cursedSeventh);
            return portal;
        }

        public static Thing_MagicBulletPortal SpawnWarmupPortal(Map map, Pawn caster, Verb verb, LocalTargetInfo target, float scale = 0.82f)
        {
            if (map == null || caster == null || DerFreischutzDefOf.LC_MagicBulletPortalFX == null)
            {
                return null;
            }

            IntVec3 anchor = caster.Position.ClampInsideMap(map);
            Thing_MagicBulletPortal portal = (Thing_MagicBulletPortal)GenSpawn.Spawn(DerFreischutzDefOf.LC_MagicBulletPortalFX, anchor, map);
            portal.InitializeForWarmup(caster, verb, target, scale);
            return portal;
        }

        public static void SpawnHitBurst(Map map, Vector3 pos, Vector3 dir, float scale = 0.55f, bool cursedSeventh = false)
        {
            if (map == null || DerFreischutzDefOf.LC_MagicBulletHitFX == null)
            {
                return;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            Thing_MagicBulletHitBurst burst = (Thing_MagicBulletHitBurst)GenSpawn.Spawn(DerFreischutzDefOf.LC_MagicBulletHitFX, anchor, map);
            burst.Initialize(pos, dir, scale, cursedSeventh);

            Color smokeCol = cursedSeventh
                ? new Color(0.24f, 0.12f, 0.42f, 0.65f)
                : new Color(0.10f, 0.20f, 0.42f, 0.65f);
            FleckMaker.ThrowDustPuffThick(pos, map, 0.62f, smokeCol);
        }
    }
}
