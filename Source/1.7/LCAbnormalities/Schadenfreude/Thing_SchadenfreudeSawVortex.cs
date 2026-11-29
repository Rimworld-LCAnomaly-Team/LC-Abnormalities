using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>
    /// 幸灾乐祸双电锯狂暴切割气旋（LC_SchadenfreudeSawShred _Mode=0）：
    /// 在 3 秒双电锯连切（special2）期间贴身高速对向旋转猩红锯齿环并持续迸发火星与血雾。
    /// </summary>
    public class Thing_SchadenfreudeSawVortex : Thing
    {
        private Pawn owner;
        private Vector3 lastPos;
        private int ageTicks;
        private int fadeOutTicks;
        private bool finishing;
        private const int FadeOutDuration = 12;
        private bool initialized;
        private MaterialPropertyBlock vortexProps;

        public void Initialize(Pawn schadenPawn)
        {
            owner = schadenPawn;
            lastPos = schadenPawn != null ? schadenPawn.DrawPos.Yto0() : Position.ToVector3Shifted().Yto0();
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
                    CompSchadenfreude comp = (owner as LC_SchadenfreudePawn)?.SchadenComp ?? owner.TryGetComp<CompSchadenfreude>();
                    if (comp == null || !comp.Escaped || !comp.IsWatchedActive || !comp.IsSawSpinning)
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

                        if (ageTicks % 6 == 0 && Map != null)
                        {
                            Vector3 sparkPos = lastPos + new Vector3(Rand.Range(-1.45f, 1.45f), 0f, Rand.Range(-1.15f, 1.15f));
                            FleckMaker.ThrowMicroSparks(sparkPos, Map);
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
            if (!initialized || SchadenfreudeMaterials.SawShredMat == null)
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

            CompSchadenfreude comp = (owner as LC_SchadenfreudePawn)?.SchadenComp ?? owner?.TryGetComp<CompSchadenfreude>();
            float baseDiam = (comp != null ? comp.PropsSchaden.spinRadius : 3.2f) * 2.02f;
            float ageSecs = ageTicks / 60f;
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;

            vortexProps ??= new MaterialPropertyBlock();
            vortexProps.SetColor(SchadenfreudeMaterials.PropColor, new Color(0.76f, 0.88f, 0.92f, 1.0f));
            vortexProps.SetColor(SchadenfreudeMaterials.PropBloodColor, new Color(0.95f, 0.06f, 0.09f, 1.0f));
            vortexProps.SetColor(SchadenfreudeMaterials.PropSparkColor, new Color(1.0f, 0.82f, 0.42f, 1.0f));
            vortexProps.SetFloat(SchadenfreudeMaterials.PropProgress, 0.5f);
            vortexProps.SetFloat(SchadenfreudeMaterials.PropAgeSecs, ageSecs);
            vortexProps.SetFloat(SchadenfreudeMaterials.PropAlpha, alpha * 0.94f);
            vortexProps.SetFloat(SchadenfreudeMaterials.PropSpinSpeed, finishing ? 10f : 26f);
            vortexProps.SetFloat(SchadenfreudeMaterials.PropMode, 0f);

            float size = finishing
                ? Mathf.Lerp(baseDiam, baseDiam * 0.65f, fadeOutTicks / (float)FadeOutDuration)
                : baseDiam + 0.22f * Mathf.Sin(ageSecs * 28f);

            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(pos.x, alt, pos.z),
                Quaternion.identity,
                new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, mat, SchadenfreudeMaterials.SawShredMat, 0, null, 0, vortexProps);
        }
    }
}
