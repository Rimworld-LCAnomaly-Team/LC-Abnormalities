using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.BigBird
{
    /// <summary>大鸟与目灯 VFX 生成辅助工具。</summary>
    public static class BigBirdVfxUtility
    {
        public static Thing_BigBirdBlackoutAura SpawnBlackoutAura(Pawn bigBird, float radius = 11.5f)
        {
            if (bigBird == null || !bigBird.Spawned || bigBird.Map == null || BigBirdDefOf.LC_BigBirdBlackoutAuraFX == null)
            {
                return null;
            }

            Thing_BigBirdBlackoutAura aura = (Thing_BigBirdBlackoutAura)GenSpawn.Spawn(
                BigBirdDefOf.LC_BigBirdBlackoutAuraFX, bigBird.Position, bigBird.Map);
            aura.Initialize(bigBird, radius);
            return aura;
        }

        public static void SpawnEnchantWave(Map map, Vector3 pos, float radius, int duration = 56, Color? color = null, float intensity = 1.45f)
        {
            if (map == null || BigBirdDefOf.LC_BigBirdEnchantWaveFX == null)
            {
                return;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            Thing_BigBirdEnchantWave wave = (Thing_BigBirdEnchantWave)GenSpawn.Spawn(
                BigBirdDefOf.LC_BigBirdEnchantWaveFX, anchor, map);
            wave.Initialize(pos, radius, duration, color, intensity);

            FleckMaker.ThrowDustPuffThick(pos, map, 2.2f, new Color(1.0f, 0.84f, 0.24f));
            FleckMaker.ThrowMicroSparks(pos, map);
        }

        public static Thing_BigBirdEyeMark SpawnEnchantEyeMark(Pawn victim, Pawn bigBird)
        {
            if (victim == null || !victim.Spawned || victim.Map == null || BigBirdDefOf.LC_BigBirdEyeMarkFX == null)
            {
                return null;
            }

            Thing_BigBirdEyeMark mark = (Thing_BigBirdEyeMark)GenSpawn.Spawn(
                BigBirdDefOf.LC_BigBirdEyeMarkFX, victim.Position, victim.Map);
            mark.InitializeEnchantMark(victim, bigBird);
            return mark;
        }

        public static void SpawnLampEyeMark(Pawn victim, int duration = 75)
        {
            if (victim == null || !victim.Spawned || victim.Map == null || BigBirdDefOf.LC_BigBirdEyeMarkFX == null)
            {
                return;
            }

            Thing_BigBirdEyeMark mark = (Thing_BigBirdEyeMark)GenSpawn.Spawn(
                BigBirdDefOf.LC_BigBirdEyeMarkFX, victim.Position, victim.Map);
            mark.InitializeLampMark(victim, duration);
        }

        public static void SpawnBiteBurst(Map map, Vector3 pos, float scale = 3.2f, int duration = 38, bool windup = false)
        {
            if (map == null || BigBirdDefOf.LC_BigBirdBiteBurstFX == null)
            {
                return;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            Thing_BigBirdBiteBurst burst = (Thing_BigBirdBiteBurst)GenSpawn.Spawn(
                BigBirdDefOf.LC_BigBirdBiteBurstFX, anchor, map);
            burst.Initialize(pos, scale, duration, windup);

            if (!windup)
            {
                FleckMaker.ThrowDustPuffThick(pos, map, 2.0f, new Color(0.18f, 0.04f, 0.08f));
                FleckMaker.ThrowDustPuffThick(pos, map, 1.4f, new Color(0.75f, 0.08f, 0.08f));
                FleckMaker.ThrowMicroSparks(pos, map);
                if (Find.CurrentMap == map && Find.CameraDriver != null)
                {
                    Find.CameraDriver.shaker.DoShake(0.65f);
                }
            }
        }

        public static void SpawnLampImpact(Map map, Vector3 pos, float radius = 2.2f, bool proc = false)
        {
            if (map == null || BigBirdDefOf.LC_LampImpactFX == null)
            {
                return;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            Thing_LampImpactVFX fx = (Thing_LampImpactVFX)GenSpawn.Spawn(
                BigBirdDefOf.LC_LampImpactFX, anchor, map);
            fx.Initialize(pos, radius, proc);

            FleckMaker.ThrowDustPuffThick(pos, map, proc ? 1.85f : 1.35f, new Color(0.14f, 0.08f, 0.18f));
            FleckMaker.ThrowDustPuffThick(pos, map, proc ? 1.60f : 1.10f, new Color(1.0f, 0.80f, 0.22f));
            FleckMaker.ThrowMicroSparks(pos, map);
        }
    }
}
