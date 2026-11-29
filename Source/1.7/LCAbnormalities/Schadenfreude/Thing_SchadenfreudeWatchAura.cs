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
    /// 幸灾乐祸监控光圈 / 危险预警光环（LC_SchadenfreudeKeyholeAura _Mode=0）：
    /// 1) 收容作业期间玩家注视时，光圈由冷铁灰急速转向猩红，并显示注视计时进度；
    /// 2) 突破后发动双电锯必杀蓄力（SawWindup）时，投射 3.2 格范围的猩红锁孔警戒环。
    /// </summary>
    public class Thing_SchadenfreudeWatchAura : Thing
    {
        private Pawn owner;
        private bool isSawTelegraph;
        private int ageTicks;
        private bool initialized;
        private MaterialPropertyBlock auraProps;

        public void Initialize(Pawn schadenPawn, bool sawTelegraphMode)
        {
            owner = schadenPawn;
            isSawTelegraph = sawTelegraphMode;
            ageTicks = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || owner == null || owner.Destroyed || owner.Dead || owner.MapHeld != Map)
            {
                Destroy();
                return;
            }

            CompSchadenfreude comp = (owner as LC_SchadenfreudePawn)?.SchadenComp ?? owner.TryGetComp<CompSchadenfreude>();
            if (comp == null)
            {
                Destroy();
                return;
            }

            bool keepAlive = isSawTelegraph
                ? (comp.Escaped && comp.IsWatchedActive && comp.IsSawWindingUp)
                : (!comp.Escaped && comp.WatchedWorkTicks > 0);

            if (!keepAlive)
            {
                Destroy();
                return;
            }

            ageTicks++;
            IntVec3 hostCell = owner.PositionHeld;
            if (hostCell.InBounds(Map) && Position != hostCell)
            {
                Position = hostCell;
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (!initialized || owner == null || SchadenfreudeMaterials.KeyholeAuraMat == null)
            {
                return;
            }

            CompSchadenfreude comp = (owner as LC_SchadenfreudePawn)?.SchadenComp ?? owner.TryGetComp<CompSchadenfreude>();
            if (comp == null)
            {
                return;
            }

            float prog = isSawTelegraph ? comp.SawWindupProgress : comp.WatchedWorkProgress;
            float fadeIn = Mathf.Clamp01(ageTicks / 8f);
            float ageSecs = ageTicks / 60f;
            Vector3 origin = (owner.Spawned ? owner.DrawPos : owner.PositionHeld.ToVector3Shifted()).Yto0();
            float alt = isSawTelegraph
                ? AltitudeLayer.Blueprint.AltitudeFor() + 0.03f
                : AltitudeLayer.MoteOverhead.AltitudeFor() + 0.01f;

            auraProps ??= new MaterialPropertyBlock();
            auraProps.SetColor(SchadenfreudeMaterials.PropColor, isSawTelegraph
                ? new Color(0.88f, 0.34f, 0.24f, 1.0f)
                : new Color(0.62f, 0.74f, 0.80f, 1.0f));
            auraProps.SetColor(SchadenfreudeMaterials.PropDangerColor, new Color(0.96f, 0.10f, 0.12f, 1.0f));
            auraProps.SetColor(SchadenfreudeMaterials.PropCoreColor, new Color(1.0f, 0.90f, 0.88f, 1.0f));
            auraProps.SetFloat(SchadenfreudeMaterials.PropProgress, prog);
            auraProps.SetFloat(SchadenfreudeMaterials.PropAgeSecs, ageSecs);
            auraProps.SetFloat(SchadenfreudeMaterials.PropAlpha, fadeIn * (isSawTelegraph ? 0.94f : Mathf.Lerp(0.55f, 0.98f, prog)));
            auraProps.SetFloat(SchadenfreudeMaterials.PropMode, 0f);

            float diameter = isSawTelegraph
                ? Mathf.Lerp(comp.PropsSchaden.spinRadius * 1.85f, comp.PropsSchaden.spinRadius * 2.10f, prog)
                : Mathf.Lerp(2.35f, 3.05f, prog);

            Matrix4x4 mat = Matrix4x4.TRS(
                new Vector3(origin.x, alt, origin.z),
                Quaternion.identity,
                new Vector3(diameter, 1f, diameter));
            Graphics.DrawMesh(MeshPool.plane10, mat, SchadenfreudeMaterials.KeyholeAuraMat, 0, null, 0, auraProps);
        }
    }
}
