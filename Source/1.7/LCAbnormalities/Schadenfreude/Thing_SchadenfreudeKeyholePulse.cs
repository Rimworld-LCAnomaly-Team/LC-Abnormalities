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
    /// 锁孔注视冲击波与窥视之眼闪现（LC_SchadenfreudeKeyholeAura _Mode=1 + 解包 KeyholeEye 贴图）：
    /// 用于幸灾乐祸视野激活变形、双电锯启动以及 E.G.O. 武器“凝视”高叠层触发。
    /// </summary>
    public class Thing_SchadenfreudeKeyholePulse : Thing
    {
        private Vector3 exactPos;
        private float maxScale = 3.2f;
        private int ageTicks;
        private int durationTicks = 26;
        private bool showKeyholeSprite = true;
        private bool initialized;
        private MaterialPropertyBlock pulseProps;
        private MaterialPropertyBlock eyeProps;

        public void Initialize(Vector3 pos, float scale = 3.2f, int lifeTicks = 26, bool withEyeMedallion = true)
        {
            exactPos = pos.Yto0();
            maxScale = Mathf.Max(1.0f, scale);
            durationTicks = Mathf.Clamp(lifeTicks, 12, 60);
            showKeyholeSprite = withEyeMedallion;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || ++ageTicks >= durationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || SchadenfreudeMaterials.KeyholeAuraMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f;

            pulseProps ??= new MaterialPropertyBlock();
            pulseProps.SetColor(SchadenfreudeMaterials.PropColor, new Color(0.68f, 0.78f, 0.84f, 1.0f));
            pulseProps.SetColor(SchadenfreudeMaterials.PropDangerColor, new Color(0.95f, 0.10f, 0.14f, 1.0f));
            pulseProps.SetColor(SchadenfreudeMaterials.PropCoreColor, new Color(1.0f, 0.92f, 0.90f, 1.0f));
            pulseProps.SetFloat(SchadenfreudeMaterials.PropProgress, t);
            pulseProps.SetFloat(SchadenfreudeMaterials.PropAgeSecs, ageTicks / 60f);
            pulseProps.SetFloat(SchadenfreudeMaterials.PropAlpha, 0.95f);
            pulseProps.SetFloat(SchadenfreudeMaterials.PropMode, 1f);

            float sz = maxScale * Mathf.Lerp(0.55f, 1.15f, 1f - Mathf.Pow(1f - t, 2f));
            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(exactPos.x, alt, exactPos.z),
                Quaternion.identity,
                new Vector3(sz, 1f, sz));
            Graphics.DrawMesh(MeshPool.plane10, mat, SchadenfreudeMaterials.KeyholeAuraMat, 0, null, 0, pulseProps);

            if (showKeyholeSprite && SchadenfreudeMaterials.KeyholeEyeMat != null)
            {
                float eyeAlpha = Mathf.Sin(Mathf.Clamp01(t * 1.25f) * Mathf.PI) * (1f - t * 0.35f) * 0.88f;
                if (eyeAlpha > 0.02f)
                {
                    eyeProps ??= new MaterialPropertyBlock();
                    eyeProps.SetColor(ShaderPropertyIDs.Color, new Color(1f, 0.85f, 0.85f, eyeAlpha));
                    float eyeSz = Mathf.Min(1.55f, maxScale * 0.44f) * Mathf.Lerp(0.72f, 1.12f, t);
                    Matrix4x4 eyeMat = Matrix4x4.TRS(
                        new Vector3(exactPos.x, alt + 0.02f, exactPos.z + 0.25f),
                        Quaternion.identity,
                        new Vector3(eyeSz, 1f, eyeSz));
                    Graphics.DrawMesh(MeshPool.plane10, eyeMat, SchadenfreudeMaterials.KeyholeEyeMat, 0, null, 0, eyeProps);
                }
            }
        }
    }
}
