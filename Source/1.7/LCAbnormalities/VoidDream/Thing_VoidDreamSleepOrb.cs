using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>
    /// 绵羊形态发射的催眠梦境光球（BakuSheepSkill / Dreamy_Ball）：
    /// 沿微幅正弦轨迹飘浮飞向目标人类，沿途洒落紫/绿梦境尘辉，命中后令目标陷入虚空催眠（LC_VoidDreamSleep）。
    /// </summary>
    public class Thing_VoidDreamSleepOrb : Thing
    {
        private Pawn caster;
        private Pawn targetPawn;
        private Vector3 exactPos;
        private Vector3 velocity;
        private float speedPerTick = 0.145f;
        private int ageTicks;
        private int maxLifetimeTicks = 170;
        private bool initialized;
        private MaterialPropertyBlock props;

        public void Initialize(Pawn source, Pawn target, Vector3 startPos, Vector3 initialDir, float speed = 0.145f, int lifetime = 170)
        {
            caster = source;
            targetPawn = target;
            exactPos = startPos.Yto0();
            Vector3 dir = initialDir.Yto0();
            if (dir.sqrMagnitude < 0.0001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();
            speedPerTick = Mathf.Clamp(speed, 0.07f, 0.28f);
            velocity = dir * speedPerTick;
            maxLifetimeTicks = Mathf.Max(30, lifetime);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || Map == null)
            {
                Destroy();
                return;
            }

            ageTicks++;
            if (ageTicks >= maxLifetimeTicks)
            {
                VoidDreamVfxUtility.SpawnCrowWave(Map, exactPos, 1.5f, duration: 22,
                    color: new Color(0.76f, 0.44f, 1.0f, 0.85f),
                    accentColor: new Color(0.38f, 0.96f, 0.66f, 0.85f),
                    intensity: 1.05f);
                Destroy();
                return;
            }

            // Gentle homing steer toward intended victim if still awake and valid
            if (targetPawn != null && !targetPawn.Dead && targetPawn.Spawned && targetPawn.Map == Map)
            {
                Vector3 toTarget = (targetPawn.DrawPos.Yto0() - exactPos);
                if (toTarget.sqrMagnitude > 0.01f)
                {
                    Vector3 desired = toTarget.normalized * speedPerTick;
                    velocity = Vector3.Lerp(velocity, desired, 0.09f).normalized * speedPerTick;
                }
            }

            // Dreamy sinusoidal lateral weave
            Vector3 perp = new Vector3(-velocity.z, 0f, velocity.x).normalized;
            float weave = Mathf.Sin(ageTicks * 0.22f) * 0.025f;
            exactPos += velocity + perp * weave;

            IntVec3 cell = exactPos.ToIntVec3();
            if (!cell.InBounds(Map))
            {
                Destroy();
                return;
            }

            if (Position != cell)
            {
                Position = cell;
            }

            // Soft alternating pink-lavender & emerald-green dream stardust trail
            if (ageTicks % 6 == 0)
            {
                Color moteCol = (ageTicks % 12 == 0)
                    ? new Color(0.84f, 0.56f, 1.0f)
                    : new Color(0.45f, 0.94f, 0.68f);
                FleckMaker.ThrowDustPuffThick(exactPos, Map, 0.55f, moteCol);
            }

            // Check impact with any awake humanlike within 0.85 cells
            IReadOnlyList<Pawn> pawns = Map.mapPawns?.AllPawnsSpawned;
            if (pawns != null)
            {
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn p = pawns[i];
                    if (p == null || p == caster || p.Dead || !p.Spawned || !(p.RaceProps?.Humanlike ?? false))
                    {
                        continue;
                    }

                    if (VoidDreamDefOf.LC_VoidDreamSleep != null
                        && (p.health?.hediffSet?.HasHediff(VoidDreamDefOf.LC_VoidDreamSleep) ?? false))
                    {
                        continue;
                    }

                    float distSq = (p.DrawPos.Yto0() - exactPos).sqrMagnitude;
                    if (distSq <= 0.85f * 0.85f)
                    {
                        TriggerSleepHit(p);
                        Destroy();
                        return;
                    }
                }
            }
        }

        private void TriggerSleepHit(Pawn victim)
        {
            Map map = Map;
            if (map == null || victim == null || victim.Dead)
            {
                return;
            }

            LCAbnormalitiesHelper.ApplyOrRefreshHediff(victim, VoidDreamDefOf.LC_VoidDreamSleep, 1f);
            LCAbnormalitiesHelper.PlaySoundAt(VoidDreamDefOf.LC_VoidDream_Skill, victim);
            VoidDreamVfxUtility.SpawnCrowWave(map, victim.DrawPos, 2.6f, duration: 30,
                color: new Color(0.76f, 0.44f, 1.0f, 1.0f),
                accentColor: new Color(0.38f, 0.96f, 0.66f, 1.0f),
                intensity: 1.35f);
            VoidDreamVfxUtility.EnsureSleepAura(victim);
            Messages.Message("LC_VoidDream_SleepMsg".Translate(victim.LabelShortCap), victim, MessageTypeDefOf.ThreatSmall, historical: false);
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || VoidDreamMaterials.OrbMat == null)
            {
                return;
            }

            float fadeIn = Mathf.Clamp01(ageTicks / 10f);
            float fadeOut = Mathf.Clamp01((maxLifetimeTicks - ageTicks) / 14f);
            float alpha = fadeIn * fadeOut;
            if (alpha <= 0.01f)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            float size = 1.25f + 0.14f * Mathf.Sin(ageSecs * 8.5f);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            props ??= new MaterialPropertyBlock();
            props.SetColor(VoidDreamMaterials.PropColor, new Color(0.78f, 0.44f, 1.0f, 1.0f));
            props.SetColor(VoidDreamMaterials.PropAccentCol, new Color(0.38f, 0.96f, 0.66f, 1.0f));
            props.SetColor(VoidDreamMaterials.PropCoreColor, new Color(1.0f, 0.97f, 1.0f, 1.0f));
            props.SetFloat(VoidDreamMaterials.PropAgeSecs, ageSecs);
            props.SetFloat(VoidDreamMaterials.PropAlpha, alpha);
            props.SetFloat(VoidDreamMaterials.PropIntensity, 1.55f);

            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.identity,
                new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, mat, VoidDreamMaterials.OrbMat, 0, null, 0, props);
        }
    }
}
