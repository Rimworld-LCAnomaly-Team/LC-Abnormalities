using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 冰雪女皇瞬态脉冲视觉特效：支持凝霜冲击波、胜出春暖玫瑰绽放及冰晶碎裂飞溅。
    /// </summary>
    public class Thing_SnowQueenFrostBurst : Thing
    {
        private Vector3 exactPos;
        private float maxRadius = 2.4f;
        private float mode = 1f;
        private Color mainColor = new Color(0.42f, 0.88f, 1.0f, 1.0f);
        private Color coreColor = new Color(0.92f, 0.98f, 1.0f, 1.0f);
        private int ageTicks;
        private int durationTicks = 36;
        private bool spawnShatterSprites;
        private MaterialPropertyBlock propsBlock;
        private MaterialPropertyBlock spriteBlock;

        public void Configure(Vector3 pos, float radius, float shaderMode, Color primary, Color core, int lifetime, bool withShatters)
        {
            exactPos = pos;
            maxRadius = Mathf.Max(0.8f, radius);
            mode = shaderMode;
            mainColor = primary;
            coreColor = core;
            durationTicks = Mathf.Max(12, lifetime);
            spawnShatterSprites = withShatters;
            ageTicks = 0;
        }

        protected override void Tick()
        {
            base.Tick();
            ageTicks++;
            if (ageTicks >= durationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            float progress = Mathf.Clamp01(ageTicks / (float)Mathf.Max(1, durationTicks));
            float fade = 1f - progress * progress;
            float ageSecs = ageTicks / 60f;

            if (propsBlock == null) propsBlock = new MaterialPropertyBlock();
            propsBlock.Clear();
            propsBlock.SetColor(SnowQueenMaterials.PropColor, mainColor);
            propsBlock.SetColor(SnowQueenMaterials.PropCoreColor, coreColor);
            propsBlock.SetFloat(SnowQueenMaterials.PropProgress, progress);
            propsBlock.SetFloat(SnowQueenMaterials.PropAgeSecs, ageSecs);
            propsBlock.SetFloat(SnowQueenMaterials.PropAlpha, fade);
            propsBlock.SetFloat(SnowQueenMaterials.PropIntensity, 1.45f);
            propsBlock.SetFloat(SnowQueenMaterials.PropMode, mode);

            float size = maxRadius * 2f;
            Vector3 drawCenter = new Vector3(exactPos.x, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f, exactPos.z);
            Matrix4x4 waveMtx = Matrix4x4.TRS(drawCenter, Quaternion.identity, new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, waveMtx, SnowQueenMaterials.FrostAuraMat, 0, null, 0, propsBlock);

            if (spawnShatterSprites && SnowQueenMaterials.IceShatterMats != null)
            {
                if (spriteBlock == null) spriteBlock = new MaterialPropertyBlock();
                spriteBlock.Clear();
                spriteBlock.SetColor(SnowQueenMaterials.PropColor, new Color(1f, 1f, 1f, Mathf.Clamp01((1f - progress) * 1.15f)));

                int shardCount = SnowQueenMaterials.IceShatterMats.Length;
                for (int i = 0; i < shardCount; i++)
                {
                    Material mat = SnowQueenMaterials.IceShatterMats[i];
                    if (mat == null) continue;
                    float baseAng = (i * (Mathf.PI * 2f / shardCount)) + 0.35f;
                    float dist = maxRadius * 0.65f * progress;
                    Vector3 shardPos = new Vector3(
                        exactPos.x + Mathf.Cos(baseAng) * dist,
                        drawCenter.y + 0.02f,
                        exactPos.z + Mathf.Sin(baseAng) * dist + progress * 0.25f);
                    float spin = baseAng * Mathf.Rad2Deg + ageSecs * (160f + i * 25f);
                    float sScale = 0.58f * Mathf.Lerp(1.1f, 0.45f, progress);
                    Matrix4x4 sMtx = Matrix4x4.TRS(shardPos, Quaternion.AngleAxis(spin, Vector3.up), new Vector3(sScale, 1f, sScale));
                    Graphics.DrawMesh(MeshPool.plane10, sMtx, mat, 0, null, 0, spriteBlock);
                }
            }

            if (Mathf.Abs(mode - 2f) < 0.25f && SnowQueenMaterials.RoseSwordMat != null)
            {
                if (spriteBlock == null) spriteBlock = new MaterialPropertyBlock();
                spriteBlock.Clear();
                spriteBlock.SetColor(SnowQueenMaterials.PropColor, new Color(1f, 0.94f, 0.92f, Mathf.Clamp01((1f - progress) * 1.1f)));

                float lift = progress * 0.45f;
                Vector3 rosePos = new Vector3(exactPos.x, drawCenter.y + 0.03f, exactPos.z + 0.25f + lift);
                float roseScale = Mathf.Lerp(0.85f, 1.35f, progress);
                Matrix4x4 roseMtx = Matrix4x4.TRS(rosePos, Quaternion.identity, new Vector3(roseScale, 1f, roseScale));
                Graphics.DrawMesh(MeshPool.plane10, roseMtx, SnowQueenMaterials.RoseSwordMat, 0, null, 0, spriteBlock);
            }
        }
    }
}
