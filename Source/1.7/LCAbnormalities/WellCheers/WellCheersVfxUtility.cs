using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>苏打 E.G.O. 武器 VFX 生成与轻量气泡粒子驱动工具。</summary>
    public static class WellCheersVfxUtility
    {
        internal static void StepBubbles(List<SodaFizzBubble> bubbles, int ageTicks, float damping)
        {
            for (int i = 0; i < bubbles.Count; i++)
            {
                SodaFizzBubble b = bubbles[i];
                b.pos += b.vel;
                b.pos.x += Mathf.Sin(ageTicks * 0.35f + b.phase) * b.swayAmp;
                b.vel.x *= damping;
                b.vel.z *= damping;
                bubbles[i] = b;
            }
        }

        internal static void DrawBubbles(List<SodaFizzBubble> bubbles, float progress, int ageTicks, float altitude, Vector3? worldOriginOffset = null)
        {
            float alpha = progress < 0.15f
                ? (progress / 0.15f)
                : Mathf.Clamp01(1f - (progress - 0.35f) / 0.65f);
            if (alpha <= 0.02f)
            {
                return;
            }

            Vector3 origin = worldOriginOffset ?? Vector3.zero;
            MaterialPropertyBlock propBlock = WellCheersMaterials.GetAlphaPropBlock(alpha * 0.92f);

            for (int i = 0; i < bubbles.Count; i++)
            {
                SodaFizzBubble b = bubbles[i];
                Material mat = WellCheersMaterials.GetBubbleMaterial(b.flavor);
                if (mat == null)
                {
                    continue;
                }

                float pulse = 1f + 0.10f * Mathf.Sin(ageTicks * 0.45f + b.phase);
                float sz = b.baseSize * Mathf.Lerp(0.85f, 1.20f, progress) * pulse;
                Vector3 drawPos = new Vector3(origin.x + b.pos.x, altitude + i * 0.002f, origin.z + b.pos.z);
                Matrix4x4 matrix = Matrix4x4.TRS(drawPos, Quaternion.identity, new Vector3(sz, 1f, sz));
                Graphics.DrawMesh(MeshPool.plane10, matrix, mat, 0, null, 0, propBlock);
            }
        }

        public static void SpawnMuzzleFizz(Map map, Vector3 muzzlePos, Vector3 dir)
        {
            if (map == null || WellCheersDefOf.LC_WellCheersMuzzleFizzFX == null)
            {
                return;
            }

            IntVec3 cell = muzzlePos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(WellCheersDefOf.LC_WellCheersMuzzleFizzFX, cell, map) is Thing_WellCheersMuzzleFizz fx)
            {
                fx.Initialize(muzzlePos, dir);
            }
        }

        public static void SpawnImpactSplash(Map map, Vector3 pos, bool hitLiving)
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

            if (WellCheersDefOf.LC_WellCheersSodaSplashFX != null
                && GenSpawn.Spawn(WellCheersDefOf.LC_WellCheersSodaSplashFX, cell, map) is Thing_WellCheersSodaSplash fx)
            {
                fx.Initialize(pos, hitLiving);
            }

            FleckMaker.ThrowDustPuffThick(pos, map, 0.52f, new Color(0.76f, 0.44f, 0.98f));
        }

        public static void SpawnHealMist(Pawn recipient)
        {
            if (recipient == null || !recipient.Spawned || recipient.Map == null)
            {
                return;
            }

            if (WellCheersDefOf.LC_WellCheersHealMistFX != null
                && GenSpawn.Spawn(WellCheersDefOf.LC_WellCheersHealMistFX, recipient.Position, recipient.Map) is Thing_WellCheersHealMist fx)
            {
                fx.Initialize(recipient);
            }

            FleckMaker.ThrowDustPuffThick(recipient.DrawPos, recipient.Map, 0.65f, new Color(0.80f, 0.66f, 1.0f));
        }
    }
}
