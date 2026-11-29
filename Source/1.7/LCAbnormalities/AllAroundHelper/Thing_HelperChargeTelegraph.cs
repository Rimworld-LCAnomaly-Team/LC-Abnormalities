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
    /// 小帮手蓄力预警特效（还原脑叶原作黄色蓄力条 + 旋转警戒光环 + 直线冲锋危险走廊预警）：
    /// 随蓄力进度 0→1 由警戒金黄渐变为猩红闪耀，并从刀刃端迸发电弧火花。
    /// </summary>
    public class Thing_HelperChargeTelegraph : Thing
    {
        private Pawn owner;
        private Vector3 targetWorldPos;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock ringProps;
        private MaterialPropertyBlock laneProps;

        public void Initialize(Pawn helperPawn, IntVec3 targetCell)
        {
            owner = helperPawn;
            targetWorldPos = targetCell.IsValid ? targetCell.ToVector3Shifted().Yto0() : (helperPawn != null ? helperPawn.DrawPos.Yto0() : Vector3.zero);
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || owner == null || owner.Destroyed || owner.Dead || !owner.Spawned || owner.Map != Map)
            {
                Destroy();
                return;
            }

            CompAllAroundHelper comp = (owner as LC_AllAroundHelperPawn)?.HelperComp ?? owner.TryGetComp<CompAllAroundHelper>();
            if (comp == null || !comp.Escaped || !comp.IsCharging)
            {
                Destroy();
                return;
            }

            ageTicks++;
            if (owner.Position.InBounds(Map) && Position != owner.Position)
            {
                Position = owner.Position;
            }

            if (comp.DashTargetCell.IsValid)
            {
                targetWorldPos = comp.DashTargetCell.ToVector3Shifted().Yto0();
            }

            // Escalating electrical sparks as turbine revs toward max charge
            float prog = comp.ChargeProgress;
            int sparkPeriod = prog > 0.65f ? 7 : 15;
            if (ageTicks % sparkPeriod == 0 && Map != null)
            {
                Vector3 basePos = owner.DrawPos.Yto0();
                Vector3 offset = new Vector3(Rand.Range(-0.75f, 0.75f), 0f, Rand.Range(-0.65f, 0.75f));
                AllAroundHelperVfxUtility.SpawnSparkBurst(Map, basePos + offset, scale: Rand.Range(0.55f, 0.95f), lifeTicks: 14, isCrimson: prog > 0.7f);
                FleckMaker.ThrowMicroSparks(basePos + offset * 0.5f, Map);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || owner == null || !owner.Spawned || AllAroundHelperMaterials.ChargeTelegraphMat == null)
            {
                return;
            }

            CompAllAroundHelper comp = (owner as LC_AllAroundHelperPawn)?.HelperComp ?? owner.TryGetComp<CompAllAroundHelper>();
            if (comp == null || !comp.IsCharging)
            {
                return;
            }

            float prog = comp.ChargeProgress;
            float fadeIn = Mathf.Clamp01(ageTicks / 10f);
            float ageSecs = ageTicks / 60f;
            Vector3 origin = owner.DrawPos.Yto0();
            float groundAlt = AltitudeLayer.Blueprint.AltitudeFor() + 0.03f;

            // Pass 1: Circular yellow -> crimson radial charging gauge & rotating hazard reticle
            ringProps ??= new MaterialPropertyBlock();
            ringProps.SetColor(AllAroundHelperMaterials.PropColor, new Color(1.0f, 0.84f, 0.14f, 1.0f));
            ringProps.SetColor(AllAroundHelperMaterials.PropDangerColor, new Color(1.0f, 0.16f, 0.10f, 1.0f));
            ringProps.SetColor(AllAroundHelperMaterials.PropCoreColor, new Color(1.0f, 0.97f, 0.82f, 1.0f));
            ringProps.SetFloat(AllAroundHelperMaterials.PropProgress, prog);
            ringProps.SetFloat(AllAroundHelperMaterials.PropAgeSecs, ageSecs);
            ringProps.SetFloat(AllAroundHelperMaterials.PropAlpha, fadeIn * 0.95f);
            ringProps.SetFloat(AllAroundHelperMaterials.PropMode, 0f);

            float ringDiameter = Mathf.Lerp(2.65f, 3.15f, prog);
            Matrix4x4 ringMat = Matrix4x4.TRS(
                new Vector3(origin.x, groundAlt + 0.01f, origin.z),
                Quaternion.identity,
                new Vector3(ringDiameter, 1f, ringDiameter));
            Graphics.DrawMesh(MeshPool.plane10, ringMat, AllAroundHelperMaterials.ChargeTelegraphMat, 0, null, 0, ringProps);

            // Pass 2: Linear Dash Danger Corridor pointing from Helper to targetCell
            Vector3 delta = targetWorldPos - origin;
            delta.y = 0f;
            float dist = delta.magnitude;
            if (dist > 0.65f)
            {
                float laneLen = Mathf.Min(dist + 0.85f, comp.PropsHelper.dashRange + 1.0f);
                Vector3 dir = delta / dist;
                Vector3 mid = origin + dir * (laneLen * 0.5f);
                Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

                laneProps ??= new MaterialPropertyBlock();
                laneProps.SetColor(AllAroundHelperMaterials.PropColor, new Color(1.0f, 0.80f, 0.12f, 0.92f));
                laneProps.SetColor(AllAroundHelperMaterials.PropDangerColor, new Color(1.0f, 0.14f, 0.10f, 1.0f));
                laneProps.SetColor(AllAroundHelperMaterials.PropCoreColor, new Color(1.0f, 0.95f, 0.78f, 1.0f));
                laneProps.SetFloat(AllAroundHelperMaterials.PropProgress, prog);
                laneProps.SetFloat(AllAroundHelperMaterials.PropAgeSecs, ageSecs);
                laneProps.SetFloat(AllAroundHelperMaterials.PropAlpha, fadeIn * 0.85f);
                laneProps.SetFloat(AllAroundHelperMaterials.PropMode, 1f);

                float laneWidth = Mathf.Lerp(1.65f, 1.95f, prog);
                Matrix4x4 laneMat = Matrix4x4.TRS(
                    new Vector3(mid.x, groundAlt, mid.z),
                    rot,
                    new Vector3(laneWidth, 1f, laneLen));
                Graphics.DrawMesh(MeshPool.plane10, laneMat, AllAroundHelperMaterials.ChargeTelegraphMat, 0, null, 0, laneProps);
            }
        }
    }
}
