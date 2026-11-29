using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    internal static class ResearcherNoteVfxUtility
    {
        public static void EnsureBearerAura(Pawn wearer, CompNotesFromCrazedResearcher tool)
        {
            if (wearer == null || wearer.Dead || !wearer.Spawned || wearer.Map == null || ResearcherNoteVfxDefOf.LC_ResearcherNoteBearerAuraFX == null)
            {
                return;
            }

            Map map = wearer.Map;
            List<Thing> existing = map.listerThings.ThingsOfDef(ResearcherNoteVfxDefOf.LC_ResearcherNoteBearerAuraFX);
            for (int i = 0; i < existing.Count; i++)
            {
                if (existing[i] is Thing_ResearcherNoteBearerAura aura && aura.HostPawn == wearer && !aura.Destroyed)
                {
                    return;
                }
            }

            if (wearer.Position.InBounds(map)
                && GenSpawn.Spawn(ResearcherNoteVfxDefOf.LC_ResearcherNoteBearerAuraFX, wearer.Position, map) is Thing_ResearcherNoteBearerAura created)
            {
                created.Attach(wearer, tool);
            }
        }

        public static void SpawnInsightPulse(Map map, Vector3 pos, bool isSafeReady)
        {
            Color primary = isSafeReady
                ? new Color(0.32f, 0.98f, 0.74f, 1.0f)
                : new Color(0.54f, 0.96f, 0.42f, 0.95f);
            Color core = new Color(0.92f, 1.0f, 0.88f, 1.0f);
            SpawnBurst(map, pos, radius: isSafeReady ? 2.4f : 1.85f, mode: 1f, primary: primary, core: core, lifetime: 30);
        }

        public static void SpawnGoreExplosion(Map map, Vector3 pos, float radius)
        {
            if (map == null)
            {
                return;
            }

            SpawnBurst(
                map,
                pos,
                radius: Mathf.Max(3.6f, radius),
                mode: 2f,
                primary: new Color(0.94f, 0.12f, 0.16f, 1.0f),
                core: new Color(1.0f, 0.62f, 0.46f, 1.0f),
                lifetime: 40);

            IntVec3 center = pos.ToIntVec3().ClampInsideMap(map);
            if (center.InBounds(map))
            {
                if (ResearcherNoteVfxDefOf.LC_ResearcherNoteGutsFX != null
                    && GenSpawn.Spawn(ResearcherNoteVfxDefOf.LC_ResearcherNoteGutsFX, center, map) is Thing_ResearcherNoteGuts guts)
                {
                    guts.Init(pos, radius);
                }

                if (RimWorld.ThingDefOf.Filth_Blood != null)
                {
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(center, Mathf.Min(3.2f, radius * 0.55f), useCenter: true))
                    {
                        if (c.InBounds(map) && c.Walkable(map) && (c == center || Rand.Chance(0.58f)))
                        {
                            FilthMaker.TryMakeFilth(c, map, RimWorld.ThingDefOf.Filth_Blood);
                        }
                    }
                }
            }
        }

        private static void SpawnBurst(Map map, Vector3 pos, float radius, float mode, Color primary, Color core, int lifetime)
        {
            if (map == null || ResearcherNoteVfxDefOf.LC_ResearcherNoteBurstFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(ResearcherNoteVfxDefOf.LC_ResearcherNoteBurstFX, cell, map) is Thing_ResearcherNoteBurst fx)
            {
                fx.Configure(pos, radius, mode, primary, core, lifetime);
            }
        }
    }
}
