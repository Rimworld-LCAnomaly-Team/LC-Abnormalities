using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>虚空之梦与 E.G.O. “梦乡”特效生成辅助工具。</summary>
    public static class VoidDreamVfxUtility
    {
        public static Thing_VoidDreamSleepOrb SpawnSleepOrb(Pawn caster, Pawn target, Vector3 startPos, Vector3 dir, float speed = 0.145f)
        {
            if (caster == null || !caster.Spawned || caster.Map == null || VoidDreamDefOf.LC_VoidDreamSleepOrbFX == null)
            {
                return null;
            }

            IntVec3 anchor = startPos.ToIntVec3().ClampInsideMap(caster.Map);
            Thing_VoidDreamSleepOrb orb = (Thing_VoidDreamSleepOrb)GenSpawn.Spawn(
                VoidDreamDefOf.LC_VoidDreamSleepOrbFX, anchor, caster.Map);
            orb.Initialize(caster, target, startPos, dir, speed);
            return orb;
        }

        public static void SpawnCrowWave(
            Map map,
            Vector3 pos,
            float radius,
            int duration = 48,
            Color? color = null,
            Color? accentColor = null,
            Color? coreColor = null,
            float intensity = 1.45f)
        {
            if (map == null || VoidDreamDefOf.LC_VoidDreamCrowWaveFX == null)
            {
                return;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            Thing_VoidDreamCrowWave wave = (Thing_VoidDreamCrowWave)GenSpawn.Spawn(
                VoidDreamDefOf.LC_VoidDreamCrowWaveFX, anchor, map);
            wave.Initialize(pos, radius, duration, color, accentColor, coreColor, intensity);
        }

        public static void EnsureSleepAura(Pawn victim)
        {
            if (victim == null || !victim.Spawned || victim.Map == null || VoidDreamDefOf.LC_VoidDreamSleepAuraFX == null)
            {
                return;
            }

            List<Thing> existing = victim.Map.listerThings?.ThingsOfDef(VoidDreamDefOf.LC_VoidDreamSleepAuraFX);
            if (existing != null)
            {
                for (int i = 0; i < existing.Count; i++)
                {
                    if (existing[i] is Thing_VoidDreamSleepAura aura && !aura.Destroyed && aura.TargetSleeper == victim)
                    {
                        return;
                    }
                }
            }

            Thing_VoidDreamSleepAura spawned = (Thing_VoidDreamSleepAura)GenSpawn.Spawn(
                VoidDreamDefOf.LC_VoidDreamSleepAuraFX, victim.Position, victim.Map);
            spawned.Initialize(victim);
        }

        public static void SpawnNightmareBurst(Map map, Vector3 pos, float scale = 3.2f)
        {
            if (map == null)
            {
                return;
            }

            if (VoidDreamDefOf.LC_VoidDreamNightmareBurstFX != null)
            {
                IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
                Thing_VoidDreamNightmareBurst burst = (Thing_VoidDreamNightmareBurst)GenSpawn.Spawn(
                    VoidDreamDefOf.LC_VoidDreamNightmareBurstFX, anchor, map);
                burst.Initialize(pos, scale, 36);
            }

            SpawnCrowWave(map, pos, scale * 1.15f, duration: 30,
                color: new Color(0.88f, 0.22f, 0.72f, 1.0f),
                accentColor: new Color(0.28f, 0.08f, 0.56f, 1.0f),
                intensity: 1.55f);

            FleckMaker.ThrowDustPuffThick(pos, map, 1.9f, new Color(0.22f, 0.06f, 0.34f));
            FleckMaker.ThrowDustPuffThick(pos, map, 1.5f, new Color(0.92f, 0.30f, 0.78f));
            FleckMaker.ThrowMicroSparks(pos, map);

            if (Find.CurrentMap == map && Find.CameraDriver != null)
            {
                Find.CameraDriver.shaker.DoShake(0.45f);
            }
        }

        public static void SpawnEgoWeaponImpact(Map map, Vector3 pos)
        {
            if (map == null)
            {
                return;
            }

            SpawnCrowWave(
                map,
                pos,
                radius: 1.45f,
                duration: 22,
                color: new Color(0.80f, 0.58f, 1.0f, 1.0f),
                accentColor: new Color(0.55f, 0.96f, 0.92f, 1.0f),
                coreColor: new Color(1.0f, 0.98f, 1.0f, 1.0f),
                intensity: 1.38f);
            FleckMaker.ThrowDustPuffThick(pos, map, 0.72f, new Color(0.88f, 0.76f, 1.0f));
            FleckMaker.ThrowMicroSparks(pos, map);
        }
    }
}
