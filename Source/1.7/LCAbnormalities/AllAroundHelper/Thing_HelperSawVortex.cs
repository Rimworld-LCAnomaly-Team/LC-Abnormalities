using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>
    /// 小帮手高速旋转冲刺（Lv3_Spin）贴身血钢电锯气旋特效：
    /// 由自定义 GLSL 450 着色器 LC_HelperSawVortex 渲染高速动态模糊钢刃、猩红血雾与高温摩擦火星。
    /// </summary>
    public class Thing_HelperSawVortex : Thing
    {
        private Pawn owner;
        private int ageTicks;
        private int fadeOutTicks;
        private bool finishing;
        private const int FadeOutDuration = 12;
        private Vector3 lastPos;
        private bool initialized;
        private MaterialPropertyBlock vortexProps;

        public void Initialize(Pawn helperPawn)
        {
            owner = helperPawn;
            lastPos = helperPawn != null ? helperPawn.DrawPos.Yto0() : Position.ToVector3Shifted().Yto0();
            ageTicks = 0;
            fadeOutTicks = 0;
            finishing = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized)
            {
                Destroy();
                return;
            }

            ageTicks++;
            if (!finishing)
            {
                if (owner == null || owner.Destroyed || owner.Dead || !owner.Spawned || owner.Map != Map)
                {
                    finishing = true;
                }
                else
                {
                    CompAllAroundHelper comp = (owner as LC_AllAroundHelperPawn)?.HelperComp ?? owner.TryGetComp<CompAllAroundHelper>();
                    if (comp == null || !comp.Escaped || !comp.IsDashing)
                    {
                        finishing = true;
                    }
                    else
                    {
                        lastPos = owner.DrawPos.Yto0();
                        if (owner.Position.InBounds(Map) && Position != owner.Position)
                        {
                            Position = owner.Position;
                        }
                    }
                }
            }
            else
            {
                fadeOutTicks++;
                if (fadeOutTicks >= FadeOutDuration)
                {
                    Destroy();
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || AllAroundHelperMaterials.SawVortexMat == null)
            {
                return;
            }

            Vector3 pos = (!finishing && owner != null && owner.Spawned) ? owner.DrawPos.Yto0() : lastPos;
            float fadeIn = Mathf.Clamp01(ageTicks / 5f);
            float fadeOut = finishing ? Mathf.Clamp01(1f - fadeOutTicks / (float)FadeOutDuration) : 1f;
            float alpha = fadeIn * fadeOut;
            if (alpha <= 0.01f)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;

            vortexProps ??= new MaterialPropertyBlock();
            vortexProps.SetColor(AllAroundHelperMaterials.PropColor, new Color(0.95f, 0.97f, 1.0f, 1.0f));
            vortexProps.SetColor(AllAroundHelperMaterials.PropBloodColor, new Color(0.95f, 0.08f, 0.08f, 1.0f));
            vortexProps.SetColor(AllAroundHelperMaterials.PropSparkColor, new Color(1.0f, 0.78f, 0.24f, 1.0f));
            vortexProps.SetFloat(AllAroundHelperMaterials.PropProgress, 0.5f);
            vortexProps.SetFloat(AllAroundHelperMaterials.PropAgeSecs, ageSecs);
            vortexProps.SetFloat(AllAroundHelperMaterials.PropAlpha, alpha * 0.95f);
            vortexProps.SetFloat(AllAroundHelperMaterials.PropSpinSpeed, finishing ? 12f : 28f);
            vortexProps.SetFloat(AllAroundHelperMaterials.PropMode, 0f);

            float size = finishing
                ? Mathf.Lerp(3.35f, 2.25f, fadeOutTicks / (float)FadeOutDuration)
                : 3.35f + 0.18f * Mathf.Sin(ageSecs * 26f);

            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(pos.x, alt, pos.z),
                Quaternion.identity,
                new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, mat, AllAroundHelperMaterials.SawVortexMat, 0, null, 0, vortexProps);
        }
    }
}
