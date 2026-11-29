using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Effect
{
    /// <summary>拟态 E.G.O. 特效生成辅助类。</summary>
    public static class MimicryVfxUtility
    {
        public static void SpawnSlash(Map map, Vector3 pos, float yawAngleDeg, float scale = 2.15f, bool flipSweep = false, bool heavy = false, int lifeTicks = 18, float spanRad = 2.75f)
        {
            if (map == null || Def.ThingDefOf.LC_MimicrySlashFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(Def.ThingDefOf.LC_MimicrySlashFX, cell, map) is Thing_MimicrySlash slash)
            {
                slash.Initialize(pos, yawAngleDeg, scale, flipSweep, heavy, lifeTicks, spanRad);
            }
        }

        public static void SpawnGroundRupture(Map map, Vector3 pos, float yawAngleDeg, float scale = 3.2f, int lifeTicks = 28)
        {
            if (map == null || Def.ThingDefOf.LC_MimicryGroundRuptureFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(Def.ThingDefOf.LC_MimicryGroundRuptureFX, cell, map) is Thing_MimicryGroundRupture rupture)
            {
                rupture.Initialize(pos, yawAngleDeg, scale, lifeTicks);
            }
        }

        public static void SpawnChargeAura(Pawn caster, Verb warmupVerb, int warmupTicks)
        {
            if (caster == null || caster.MapHeld == null || Def.ThingDefOf.LC_MimicryChargeAuraFX == null)
            {
                return;
            }

            IntVec3 cell = caster.PositionHeld.ClampInsideMap(caster.MapHeld);
            if (!cell.InBounds(caster.MapHeld))
            {
                return;
            }

            if (GenSpawn.Spawn(Def.ThingDefOf.LC_MimicryChargeAuraFX, cell, caster.MapHeld) is Thing_MimicryChargeAura aura)
            {
                aura.Initialize(caster, warmupVerb, warmupTicks);
            }
        }
    }
}
