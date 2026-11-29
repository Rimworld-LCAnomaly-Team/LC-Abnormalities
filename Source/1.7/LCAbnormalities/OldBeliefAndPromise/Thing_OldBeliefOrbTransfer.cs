using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.OldBeliefAndPromise
{
    /// <summary>
    /// 原作 Spine（2_Get_marble / 5_Sucess_give_marble / 4_Fail）中的弹珠献祭与返还飞光特效：
    /// 献祭武器精神球飞入水晶球，成功后圣金宝珠（Marble_s）飞返员工并爆发金芒，失败时黑紫碎珠（Marble_d）于员工头顶崩裂。
    /// </summary>
    public class Thing_OldBeliefOrbTransfer : Thing
    {
        private Vector3 startPos;
        private Vector3 endPos;
        private Pawn trackEndPawn;
        private bool isGoldenSuccess;
        private bool shatterOnEnd;
        private int ageTicks;
        private int durationTicks = 32;
        private bool initialized;
        private MaterialPropertyBlock orbProps;
        private MaterialPropertyBlock glowProps;

        public void Initialize(Vector3 from, Vector3 to, Pawn endPawn, bool goldenSuccess, bool shatter, int duration = 32)
        {
            startPos = from.Yto0();
            endPos = to.Yto0();
            trackEndPawn = endPawn;
            isGoldenSuccess = goldenSuccess;
            shatterOnEnd = shatter;
            durationTicks = Mathf.Max(14, duration);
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

            if (trackEndPawn != null && trackEndPawn.Spawned && trackEndPawn.Map == Map)
            {
                endPos = trackEndPawn.DrawPos.Yto0() + new Vector3(0f, 0f, 0.35f);
            }

            ageTicks++;
            Vector3 cur = CurrentWorldPos();

            if (ageTicks % 4 == 0)
            {
                Color dust = isGoldenSuccess
                    ? new Color(1.0f, 0.86f, 0.28f)
                    : (shatterOnEnd ? new Color(0.32f, 0.16f, 0.52f) : new Color(0.38f, 0.85f, 1.0f));
                FleckMaker.ThrowDustPuffThick(cur, Map, 0.42f, dust);
            }

            if (ageTicks >= durationTicks)
            {
                if (isGoldenSuccess)
                {
                    FleckMaker.ThrowMicroSparks(endPos, Map);
                    FleckMaker.ThrowDustPuffThick(endPos, Map, 1.25f, new Color(1.0f, 0.88f, 0.34f));
                }
                else if (shatterOnEnd)
                {
                    FleckMaker.ThrowMicroSparks(endPos, Map);
                    FleckMaker.ThrowDustPuffThick(endPos, Map, 1.45f, new Color(0.24f, 0.12f, 0.40f));
                }
                Destroy();
            }
        }

        private Vector3 CurrentWorldPos()
        {
            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float smooth = t * t * (3f - 2f * t);
            Vector3 pos = Vector3.Lerp(startPos, endPos, smooth);
            pos.z += Mathf.Sin(t * Mathf.PI) * 0.55f;
            return pos;
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized)
            {
                return;
            }

            float t = Mathf.Clamp01(ageTicks / (float)durationTicks);
            float alpha = Mathf.Clamp01(ageTicks / 6f) * Mathf.Clamp01((durationTicks - ageTicks) / 6f + 0.35f);
            Vector3 pos = CurrentWorldPos();
            float alt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.08f;

            // Additive glow behind the flying marble
            if (OldBeliefMaterials.BallSuccessLightSmallMat != null)
            {
                Color glowCol = isGoldenSuccess
                    ? new Color(1.0f, 0.88f, 0.36f, 0.85f * alpha)
                    : (shatterOnEnd
                        ? new Color(0.54f, 0.24f, 0.90f, 0.82f * alpha)
                        : new Color(0.32f, 0.88f, 1.0f, 0.78f * alpha));

                glowProps ??= new MaterialPropertyBlock();
                glowProps.SetColor(OldBeliefMaterials.PropColor, glowCol);

                float glowSize = 0.72f + 0.14f * Mathf.Sin(t * Mathf.PI * 3f);
                Matrix4x4 gMat = Matrix4x4.TRS(
                    new Vector3(pos.x, alt - 0.005f, pos.z),
                    Quaternion.identity,
                    new Vector3(glowSize, 1f, glowSize));
                Graphics.DrawMesh(MeshPool.plane10, gMat, OldBeliefMaterials.BallSuccessLightSmallMat, 0, null, 0, glowProps);
            }

            Material orbMat = isGoldenSuccess ? OldBeliefMaterials.MarbleSuccessMat : OldBeliefMaterials.MarbleDarkMat;
            if (orbMat != null)
            {
                float orbSize = shatterOnEnd
                    ? Mathf.Lerp(0.48f, 0.20f, Mathf.Pow(t, 2f))
                    : 0.44f + 0.08f * Mathf.Sin(t * Mathf.PI);
                orbProps ??= new MaterialPropertyBlock();
                orbProps.SetColor(OldBeliefMaterials.PropColor, new Color(1f, 1f, 1f, alpha));

                Matrix4x4 oMat = Matrix4x4.TRS(
                    new Vector3(pos.x, alt, pos.z),
                    Quaternion.AngleAxis(ageTicks * (shatterOnEnd ? 14f : 5f), Vector3.up),
                    new Vector3(orbSize, 1f, orbSize));
                Graphics.DrawMesh(MeshPool.plane10, oMat, orbMat, 0, null, 0, orbProps);
            }
        }
    }
}
