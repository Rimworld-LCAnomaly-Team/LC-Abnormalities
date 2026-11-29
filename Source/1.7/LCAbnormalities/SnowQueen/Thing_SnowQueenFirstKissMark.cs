using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 冰雪女皇“初吻”员工头顶/肩畔的冰晶吻痕随行特效。
    /// </summary>
    public class Thing_SnowQueenFirstKissMark : Thing
    {
        private Pawn hostPawn;
        private int ageTicks;
        private MaterialPropertyBlock shardProps;
        private MaterialPropertyBlock auraProps;

        public Pawn HostPawn => hostPawn;

        public void Attach(Pawn target)
        {
            hostPawn = target;
            ageTicks = 0;
        }

        protected override void Tick()
        {
            base.Tick();
            ageTicks++;

            bool hasKiss = hostPawn != null
                && !hostPawn.Dead
                && hostPawn.Spawned
                && SnowQueenDefOf.LC_SnowQueenKiss != null
                && hostPawn.health?.hediffSet?.HasHediff(SnowQueenDefOf.LC_SnowQueenKiss) == true;
            if (!hasKiss || Map == null || hostPawn.Map != Map)
            {
                Destroy();
                return;
            }

            if (hostPawn.Position.InBounds(Map) && Position != hostPawn.Position)
            {
                Position = hostPawn.Position;
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (hostPawn == null || !hostPawn.Spawned)
            {
                return;
            }

            float ageSecs = ageTicks / 60f;
            Vector3 hostPos = hostPawn.DrawPos;
            float bob = Mathf.Sin(ageSecs * 2.8f) * 0.045f;
            Vector3 shardPos = new Vector3(hostPos.x + 0.30f, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f, hostPos.z + 0.36f + bob);

            if (auraProps == null) auraProps = new MaterialPropertyBlock();
            auraProps.Clear();
            auraProps.SetColor(SnowQueenMaterials.PropColor, new Color(0.45f, 0.90f, 1.0f, 0.45f));
            auraProps.SetColor(SnowQueenMaterials.PropCoreColor, new Color(0.92f, 0.98f, 1.0f, 0.70f));
            auraProps.SetFloat(SnowQueenMaterials.PropProgress, 0.25f);
            auraProps.SetFloat(SnowQueenMaterials.PropAgeSecs, ageSecs);
            auraProps.SetFloat(SnowQueenMaterials.PropAlpha, 0.55f);
            auraProps.SetFloat(SnowQueenMaterials.PropIntensity, 1.0f);
            auraProps.SetFloat(SnowQueenMaterials.PropMode, 0f);
            Matrix4x4 ringMtx = Matrix4x4.TRS(new Vector3(shardPos.x, shardPos.y - 0.01f, shardPos.z), Quaternion.identity, new Vector3(0.62f, 1f, 0.62f));
            Graphics.DrawMesh(MeshPool.plane10, ringMtx, SnowQueenMaterials.FrostAuraMat, 0, null, 0, auraProps);

            if (shardProps == null) shardProps = new MaterialPropertyBlock();
            shardProps.Clear();
            shardProps.SetColor(SnowQueenMaterials.PropColor, new Color(1f, 1f, 1f, 0.94f));
            shardProps.SetColor(SnowQueenMaterials.PropGlowColor, new Color(0.55f, 0.94f, 1.0f, 1.0f));
            shardProps.SetFloat(SnowQueenMaterials.PropAgeSecs, ageSecs);
            shardProps.SetFloat(SnowQueenMaterials.PropUrgency, 0.15f);
            shardProps.SetFloat(SnowQueenMaterials.PropShimmer, 1.25f);

            float tilt = Mathf.Sin(ageSecs * 1.9f) * 8f;
            Matrix4x4 shardMtx = Matrix4x4.TRS(shardPos, Quaternion.AngleAxis(tilt, Vector3.up), new Vector3(0.55f, 1f, 0.55f));
            Graphics.DrawMesh(MeshPool.plane10, shardMtx, SnowQueenMaterials.FirstKissShardMat, 0, null, 0, shardProps);
        }
    }
}
