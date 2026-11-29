using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    public static class HeavenVfxUtility
    {
        public static void SpawnSpearThrust(Map map, Vector3 origin, float yawDeg, float lengthScale = 3.2f, float widthScale = 1.15f, int lifeTicks = 18)
        {
            if (map == null || Def.ThingDefOf.LC_HeavenThrustFX == null)
            {
                return;
            }

            IntVec3 cell = origin.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(Def.ThingDefOf.LC_HeavenThrustFX, cell, map) is Thing_HeavenSpearThrust fx)
            {
                fx.Initialize(origin, yawDeg, shaderMode: 0f, sx: lengthScale, sz: widthScale, lifeTicks: lifeTicks);
            }
        }

        public static void SpawnRootSpire(Map map, Vector3 center, float yawDeg, float widthScale = 1.65f, float heightScale = 2.4f, int lifeTicks = 36)
        {
            if (map == null || Def.ThingDefOf.LC_HeavenThrustFX == null)
            {
                return;
            }

            IntVec3 cell = center.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(Def.ThingDefOf.LC_HeavenThrustFX, cell, map) is Thing_HeavenSpearThrust fx)
            {
                fx.Initialize(center, yawDeg, shaderMode: 1f, sx: widthScale, sz: heightScale, lifeTicks: lifeTicks);
            }
        }
    }
}
