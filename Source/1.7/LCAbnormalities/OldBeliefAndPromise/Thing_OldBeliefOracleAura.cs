using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.OldBeliefAndPromise
{
    /// <summary>
    /// 古老的信念与承诺仪式旋涡灵光：
    /// 交互祈愿（3_Doing）期间在神谕水晶球与祈愿者之间呈现青蓝旋转旋涡与细微能量牵引；
    /// 祈愿结束后随赐福金光或背叛暗蚀自然淡出。
    /// </summary>
    public class Thing_OldBeliefOracleAura : Thing
    {
        private Thing hostEntity;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock auraProps;
        private MaterialPropertyBlock beamProps;

        public Thing HostEntity => hostEntity;

        public void Initialize(Thing entity)
        {
            hostEntity = entity;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || hostEntity == null || hostEntity.Destroyed || Map == null)
            {
                Destroy();
                return;
            }

            CompOldBeliefAndPromise comp = (hostEntity as ThingWithComps)?.TryGetComp<CompOldBeliefAndPromise>();
            if (comp == null || !comp.IsOperational || comp.ActiveMap != Map || !comp.IsVisualSessionActive)
            {
                Destroy();
                return;
            }

            ageTicks++;
            IntVec3 pos = comp.ActivePosition;
            if (pos.IsValid && pos.InBounds(Map) && Position != pos)
            {
                Position = pos;
            }

            if (comp.VisualPhase == OldBeliefVisualPhase.Doing && ageTicks % 14 == 0)
            {
                Vector3 center = comp.ActiveDrawPos;
                FleckMaker.ThrowDustPuffThick(
                    center + new Vector3(Rand.Range(-0.45f, 0.45f), 0f, Rand.Range(-0.25f, 0.45f)),
                    Map,
                    0.55f,
                    new Color(0.32f, 0.86f, 1.0f));
            }
            else if (comp.VisualPhase == OldBeliefVisualPhase.Success && ageTicks % 18 == 0)
            {
                Vector3 center = comp.ActiveDrawPos;
                FleckMaker.ThrowDustPuffThick(
                    center + new Vector3(Rand.Range(-0.5f, 0.5f), 0f, Rand.Range(-0.2f, 0.5f)),
                    Map,
                    0.58f,
                    new Color(1.0f, 0.88f, 0.34f));
            }
            else if (comp.VisualPhase == OldBeliefVisualPhase.Fail && ageTicks % 16 == 0)
            {
                Vector3 center = comp.ActiveDrawPos;
                FleckMaker.ThrowDustPuffThick(
                    center + new Vector3(Rand.Range(-0.45f, 0.45f), 0f, Rand.Range(-0.2f, 0.45f)),
                    Map,
                    0.62f,
                    new Color(0.24f, 0.14f, 0.38f));
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || hostEntity == null || OldBeliefMaterials.OracleAuraMat == null)
            {
                return;
            }

            CompOldBeliefAndPromise comp = (hostEntity as ThingWithComps)?.TryGetComp<CompOldBeliefAndPromise>();
            if (comp == null || !comp.IsVisualSessionActive)
            {
                return;
            }

            Vector3 anchor = comp.ActiveDrawPos.Yto0();
            float ageSecs = ageTicks / 60f;
            float fadeIn = Mathf.Clamp01(ageTicks / 14f);
            float alpha = fadeIn;
            float size = 2.65f;
            Color mainCol;
            Color coreCol;
            float intensity;
            float mode = 0f;

            switch (comp.VisualPhase)
            {
                case OldBeliefVisualPhase.Doing:
                    mainCol = new Color(0.20f, 0.78f, 1.0f, 0.92f);
                    coreCol = new Color(0.92f, 0.98f, 1.0f, 1.0f);
                    intensity = 1.25f;
                    size = 2.65f + 0.14f * Mathf.Sin(ageSecs * 7.0f);
                    break;
                case OldBeliefVisualPhase.Success:
                    mainCol = new Color(1.0f, 0.82f, 0.24f, 0.95f);
                    coreCol = new Color(1.0f, 0.98f, 0.82f, 1.0f);
                    alpha *= comp.ResultFadeAlpha;
                    intensity = 1.35f;
                    size = 2.95f;
                    break;
                default:
                    mainCol = new Color(0.42f, 0.24f, 0.74f, 0.92f);
                    coreCol = new Color(0.75f, 0.62f, 1.0f, 0.95f);
                    alpha *= comp.ResultFadeAlpha;
                    intensity = 1.25f;
                    size = 2.75f;
                    break;
            }

            if (alpha <= 0.01f)
            {
                return;
            }

            auraProps ??= new MaterialPropertyBlock();
            auraProps.SetColor(OldBeliefMaterials.PropColor, mainCol);
            auraProps.SetColor(OldBeliefMaterials.PropCoreColor, coreCol);
            auraProps.SetFloat(OldBeliefMaterials.PropProgress, 0.5f);
            auraProps.SetFloat(OldBeliefMaterials.PropAgeSecs, ageSecs);
            auraProps.SetFloat(OldBeliefMaterials.PropAlpha, alpha * 0.82f);
            auraProps.SetFloat(OldBeliefMaterials.PropIntensity, intensity);
            auraProps.SetFloat(OldBeliefMaterials.PropMode, mode);

            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() - 0.03f;
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(anchor.x, alt, anchor.z + 0.12f),
                Quaternion.identity,
                new Vector3(size, 1f, size));
            Graphics.DrawMesh(MeshPool.plane10, mat, OldBeliefMaterials.OracleAuraMat, 0, null, 0, auraProps);

            // Subtle channeling energy beam connecting the praying/oathing colonist to the sphere
            Pawn user = comp.ActiveChanneler;
            if (comp.VisualPhase == OldBeliefVisualPhase.Doing && user != null && user.Spawned && user.Map == Map && OldBeliefMaterials.TetherBeamMat != null)
            {
                Vector3 spherePos = anchor + new Vector3(0f, 0f, 0.15f);
                Vector3 userPos = user.DrawPos.Yto0() + new Vector3(0f, 0f, 0.25f);
                Vector3 delta = userPos - spherePos;
                float len = delta.magnitude;
                if (len > 0.25f)
                {
                    Vector3 mid = (spherePos + userPos) * 0.5f;
                    Quaternion rot = Quaternion.LookRotation(delta / len, Vector3.up);
                    float width = 0.11f + 0.05f * Mathf.Sin(ageSecs * 10.5f);

                    beamProps ??= new MaterialPropertyBlock();
                    beamProps.SetColor(OldBeliefMaterials.PropColor, new Color(0.32f, 0.88f, 1.0f, 0.42f * fadeIn));

                    Matrix4x4 beamMat = Matrix4x4.TRS(
                        new Vector3(mid.x, alt + 0.01f, mid.z),
                        rot,
                        new Vector3(width, 1f, len));
                    Graphics.DrawMesh(MeshPool.plane10, beamMat, OldBeliefMaterials.TetherBeamMat, 0, null, 0, beamProps);
                }
            }
        }
    }
}
