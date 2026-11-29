using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    /// <summary>
    /// 佩戴者炸裂飞溅的解包内脏碎片粒子簇（GutsAtlas 12 块血肉弧线飞散、旋转并伴随血雾消散）。
    /// </summary>
    public class Thing_ResearcherNoteGuts : Thing
    {
        private struct GutParticle
        {
            public int SpriteIndex;
            public Vector2 Direction;
            public float Distance;
            public float PeakHeight;
            public float StartAngle;
            public float SpinSpeed;
            public float Scale;
            public int Lifetime;
        }

        private readonly List<GutParticle> particles = new List<GutParticle>(14);
        private Vector3 originPos;
        private int ageTicks;
        private int maxTicks = 84;
        private MaterialPropertyBlock gutBlock;

        public void Init(Vector3 origin, float blastRadius)
        {
            originPos = origin;
            ageTicks = 0;
            maxTicks = 84;
            particles.Clear();

            float scatterMax = Mathf.Clamp(blastRadius * 0.72f, 2.0f, 4.6f);
            int count = 14;
            for (int i = 0; i < count; i++)
            {
                float angle = (i * (Mathf.PI * 2f / count)) + Rand.Range(-0.22f, 0.22f);
                particles.Add(new GutParticle
                {
                    SpriteIndex = i % ResearcherNoteMaterials.GutMats.Length,
                    Direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)),
                    Distance = Rand.Range(scatterMax * 0.35f, scatterMax),
                    PeakHeight = Rand.Range(0.45f, 1.35f),
                    StartAngle = Rand.Range(0f, 360f),
                    SpinSpeed = Rand.Range(-320f, 320f),
                    Scale = Rand.Range(0.55f, 0.88f),
                    Lifetime = Rand.Range(60, 84)
                });
            }
        }

        protected override void Tick()
        {
            base.Tick();
            ageTicks++;

            if (ageTicks <= 14 && ageTicks % 3 == 0 && Map != null && Map.flecks != null && originPos.ToIntVec3().InBounds(Map))
            {
                Vector3 mistPos = originPos + new Vector3(Rand.Range(-0.8f, 0.8f), 0f, Rand.Range(-0.8f, 0.8f));
                if (mistPos.ToIntVec3().InBounds(Map))
                {
                    FleckMaker.ThrowDustPuffThick(mistPos, Map, Rand.Range(1.0f, 1.6f), new Color(0.68f, 0.05f, 0.08f, 0.78f));
                }
            }

            if (ageTicks >= maxTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (ResearcherNoteMaterials.GutMats == null || particles.Count == 0)
            {
                return;
            }

            if (gutBlock == null) gutBlock = new MaterialPropertyBlock();
            float ageSecs = ageTicks / 60f;
            float baseY = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.02f;

            for (int i = 0; i < particles.Count; i++)
            {
                GutParticle p = particles[i];
                if (ageTicks > p.Lifetime)
                {
                    continue;
                }

                float t = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, p.Lifetime));
                // 先快后慢阻尼外飞 + 抛物线弹道高度
                float travel = 1f - Mathf.Pow(1f - Mathf.Min(1f, t * 1.25f), 2.2f);
                float arcZ = 4f * p.PeakHeight * t * (1f - t);
                float alpha = t > 0.72f ? Mathf.Lerp(1f, 0f, (t - 0.72f) / 0.28f) : 1f;

                gutBlock.Clear();
                gutBlock.SetColor(ResearcherNoteMaterials.PropColor, new Color(1f, 0.92f, 0.92f, alpha));

                Vector3 pos = new Vector3(
                    originPos.x + p.Direction.x * p.Distance * travel,
                    baseY + (i * 0.0004f),
                    originPos.z + p.Direction.y * p.Distance * travel + arcZ);
                float rot = p.StartAngle + p.SpinSpeed * ageSecs;
                Matrix4x4 mtx = Matrix4x4.TRS(pos, Quaternion.AngleAxis(rot, Vector3.up), new Vector3(p.Scale, 1f, p.Scale));
                Graphics.DrawMesh(MeshPool.plane10, mtx, ResearcherNoteMaterials.GutMats[p.SpriteIndex], 0, null, 0, gutBlock);
            }
        }
    }
}
