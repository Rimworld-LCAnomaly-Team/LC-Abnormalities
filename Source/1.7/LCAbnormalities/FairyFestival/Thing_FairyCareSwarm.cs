using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// “精灵的照料”随行护卫小精灵群特效（还原解包 Fairy_Effect_0..7 振翅动画）：
    /// 3 只散发苍白翠绿微光的小精灵围绕受照料的殖民者盘旋飞舞，并在脚下泛起柔和的荧光花粉光环。
    /// </summary>
    public class Thing_FairyCareSwarm : Thing
    {
        private Pawn hostPawn;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock auraProps;
        private MaterialPropertyBlock fairyProps;

        public Pawn HostPawn => hostPawn;

        public void Initialize(Pawn host)
        {
            hostPawn = host;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || hostPawn == null || hostPawn.Destroyed || hostPawn.Dead || !hostPawn.Spawned || hostPawn.Map != Map)
            {
                Destroy();
                return;
            }

            bool hasCare = FairyFestivalDefOf.LC_FairyCare != null
                && (hostPawn.health?.hediffSet?.HasHediff(FairyFestivalDefOf.LC_FairyCare) ?? false);
            if (!hasCare)
            {
                Destroy();
                return;
            }

            ageTicks++;
            if (hostPawn.Position.InBounds(Map) && Position != hostPawn.Position)
            {
                Position = hostPawn.Position;
            }

            // Gentle drifting emerald fairy dust motes
            if (ageTicks % 65 == 0)
            {
                Vector3 pos = hostPawn.DrawPos + new Vector3(Rand.Range(-0.45f, 0.45f), 0f, Rand.Range(-0.15f, 0.55f));
                FleckMaker.ThrowDustPuffThick(pos, Map, 0.48f, new Color(0.45f, 1.0f, 0.80f));
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || hostPawn == null || !hostPawn.Spawned)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            float fadeIn = Mathf.Clamp01(ageTicks / 24f);
            Vector3 center = hostPawn.DrawPos.Yto0();

            // 1. Soft bioluminescent mint-emerald care mist beneath/around the blessed colonist
            if (FairyFestivalMaterials.BlessingAuraMat != null)
            {
                auraProps ??= new MaterialPropertyBlock();
                auraProps.SetColor(FairyFestivalMaterials.PropColor, new Color(0.32f, 0.98f, 0.72f, 1.0f));
                auraProps.SetColor(FairyFestivalMaterials.PropCoreColor, new Color(0.86f, 1.0f, 0.94f, 1.0f));
                auraProps.SetFloat(FairyFestivalMaterials.PropProgress, 0.5f);
                auraProps.SetFloat(FairyFestivalMaterials.PropAgeSecs, ageSecs);
                auraProps.SetFloat(FairyFestivalMaterials.PropAlpha, fadeIn * 0.46f);
                auraProps.SetFloat(FairyFestivalMaterials.PropMode, 0.0f);

                float groundAlt = AltitudeLayer.Blueprint.AltitudeFor() + 0.03f;
                Matrix4x4 auraMat = Matrix4x4.TRS(
                    new Vector3(center.x, groundAlt, center.z),
                    Quaternion.identity,
                    new Vector3(1.85f, 1f, 1.85f));
                Graphics.DrawMesh(MeshPool.plane10, auraMat, FairyFestivalMaterials.BlessingAuraMat, 0, null, 0, auraProps);
            }

            // 2. Three animated wing-flapping mini fairies orbiting the host pawn (Fairy_Effect_0..7)
            float baseAlt = AltitudeLayer.MoteOverhead.AltitudeFor() + 0.03f;
            fairyProps ??= new MaterialPropertyBlock();
            fairyProps.SetColor(FairyFestivalMaterials.PropColor, new Color(1f, 1f, 1f, fadeIn));

            for (int i = 0; i < 3; i++)
            {
                float phase = ageSecs * (1.75f + i * 0.28f) + i * 2.094395f;
                float radiusX = 0.62f + 0.10f * Mathf.Sin(ageSecs * 1.4f + i);
                float radiusZ = 0.34f + 0.06f * Mathf.Cos(ageSecs * 1.9f + i * 1.3f);
                float ox = Mathf.Cos(phase) * radiusX;
                float oz = Mathf.Sin(phase) * radiusZ + 0.28f + 0.08f * Mathf.Sin(ageSecs * 4.2f + i * 1.7f);
                float depthBias = Mathf.Sin(phase) < 0f ? 0.02f : -0.02f;
                float miniScale = (0.44f + 0.05f * Mathf.Sin(ageSecs * 3.1f + i)) * fadeIn;
                float tilt = -Mathf.Sin(phase) * 10f;

                int frameIdx = ((ageTicks / 3) + i * 3) % 8;
                Material spriteMat = FairyFestivalMaterials.MiniFairyMats[frameIdx];

                Vector3 fairyPos = new Vector3(center.x + ox, baseAlt + depthBias, center.z + oz);

                // Soft glowing halo orb behind each mini fairy
                if (FairyFestivalMaterials.LightOrbMat != null)
                {
                    Matrix4x4 orbMat = Matrix4x4.TRS(
                        new Vector3(fairyPos.x, fairyPos.y - 0.005f, fairyPos.z),
                        Quaternion.identity,
                        new Vector3(miniScale * 1.55f, 1f, miniScale * 1.55f));
                    Graphics.DrawMesh(MeshPool.plane10, orbMat, FairyFestivalMaterials.LightOrbMat, 0, null, 0, fairyProps);
                }

                if (spriteMat != null)
                {
                    Matrix4x4 fMat = Matrix4x4.TRS(
                        fairyPos,
                        Quaternion.AngleAxis(tilt, Vector3.up),
                        new Vector3(miniScale, 1f, miniScale));
                    Graphics.DrawMesh(MeshPool.plane10, fMat, spriteMat, 0, null, 0, fairyProps);
                }
            }
        }
    }
}
