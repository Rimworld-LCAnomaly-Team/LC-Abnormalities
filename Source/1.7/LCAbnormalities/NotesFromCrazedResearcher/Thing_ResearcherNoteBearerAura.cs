using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    /// <summary>
    /// 佩戴“癫狂研究员的笔记”期间的随行视觉表现：
    /// 脚下环绕躁动符文阵、肩侧盘旋浮空笔记本；当完成安全归还条件时转绿松辉光，当累计承伤逼近阈值时剧烈膨胀颤抖泛红。
    /// </summary>
    public class Thing_ResearcherNoteBearerAura : Thing
    {
        private Pawn hostPawn;
        private CompNotesFromCrazedResearcher toolComp;
        private int ageTicks;
        private MaterialPropertyBlock auraProps;
        private MaterialPropertyBlock noteProps;

        public Pawn HostPawn => hostPawn;

        public void Attach(Pawn bearer, CompNotesFromCrazedResearcher tool)
        {
            hostPawn = bearer;
            toolComp = tool;
            ageTicks = 0;
        }

        private HediffComp_ResearcherNote ResolveNoteComp()
        {
            HediffDef def = toolComp?.Props?.equipHediffDef ?? HediffDef.Named("LC_ResearcherNoteBuff");
            HediffComp_ResearcherNote comp = hostPawn?.health?.hediffSet?.GetFirstHediffOfDef(def)?.TryGetComp<HediffComp_ResearcherNote>();
            if (toolComp == null && comp?.toolThing != null)
            {
                toolComp = comp.toolThing.TryGetComp<CompNotesFromCrazedResearcher>();
            }
            return comp;
        }

        protected override void Tick()
        {
            base.Tick();
            ageTicks++;

            HediffComp_ResearcherNote noteComp = ResolveNoteComp();
            if (hostPawn == null || hostPawn.Dead || !hostPawn.Spawned || Map == null || hostPawn.Map != Map || noteComp == null)
            {
                Destroy();
                return;
            }

            if (hostPawn.Position.InBounds(Map) && Position != hostPawn.Position)
            {
                Position = hostPawn.Position;
            }

            float maxDmg = Mathf.Max(1f, noteComp.Props?.maxCumulativeDamage ?? 60f);
            float dangerAmt = Mathf.Clamp01(noteComp.CumulativeDamageTaken / maxDmg);
            if (dangerAmt >= 0.45f && ageTicks % 16 == 0 && Map.flecks != null && Position.InBounds(Map))
            {
                Vector3 bloodPuff = hostPawn.DrawPos + new Vector3(Rand.Range(-0.25f, 0.25f), 0f, Rand.Range(-0.1f, 0.35f));
                if (bloodPuff.ToIntVec3().InBounds(Map))
                {
                    FleckMaker.ThrowDustPuffThick(bloodPuff, Map, Rand.Range(0.55f, 0.90f), new Color(0.88f, 0.14f, 0.20f, 0.65f));
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (hostPawn == null || !hostPawn.Spawned)
            {
                return;
            }

            HediffComp_ResearcherNote noteComp = ResolveNoteComp();
            if (noteComp == null)
            {
                return;
            }

            float maxDmg = Mathf.Max(1f, noteComp.Props?.maxCumulativeDamage ?? 60f);
            float dangerAmt = Mathf.Clamp01(noteComp.CumulativeDamageTaken / maxDmg);
            int minTicks = toolComp?.PropsNote?.minSafeReturnTicks ?? 1800;
            int equipTicks = toolComp != null ? toolComp.CurrentEquipTicks : 0;
            bool isReady = equipTicks >= minTicks && noteComp.CompletedStudies >= 1;
            float readyAmt = isReady ? 1f : 0f;

            float ageSecs = ageTicks / 60f;
            Vector3 hostPos = hostPawn.DrawPos;

            Color auraCol = dangerAmt >= 0.45f
                ? Color.Lerp(new Color(0.95f, 0.42f, 0.20f, 0.85f), new Color(1.0f, 0.15f, 0.22f, 0.98f), (dangerAmt - 0.45f) / 0.55f)
                : (isReady
                    ? new Color(0.30f, 0.96f, 0.72f, 0.82f)
                    : new Color(0.56f, 0.94f, 0.38f, 0.74f));
            Color coreCol = dangerAmt >= 0.45f
                ? new Color(1.0f, 0.72f, 0.68f, 0.95f)
                : new Color(0.92f, 1.0f, 0.86f, 0.90f);

            // 1. 脚下狂热研究符文光环
            if (auraProps == null) auraProps = new MaterialPropertyBlock();
            auraProps.Clear();
            auraProps.SetColor(ResearcherNoteMaterials.PropColor, auraCol);
            auraProps.SetColor(ResearcherNoteMaterials.PropCoreColor, coreCol);
            auraProps.SetFloat(ResearcherNoteMaterials.PropProgress, dangerAmt);
            auraProps.SetFloat(ResearcherNoteMaterials.PropAgeSecs, ageSecs);
            auraProps.SetFloat(ResearcherNoteMaterials.PropAlpha, 0.78f);
            auraProps.SetFloat(ResearcherNoteMaterials.PropIntensity, 1.25f + dangerAmt * 0.45f);
            auraProps.SetFloat(ResearcherNoteMaterials.PropMode, 0f);

            float auraScale = Mathf.Lerp(1.60f, 2.25f, dangerAmt);
            Vector3 auraPos = new Vector3(hostPos.x, AltitudeLayer.MoteLow.AltitudeFor(), hostPos.z);
            Matrix4x4 auraMtx = Matrix4x4.TRS(auraPos, Quaternion.identity, new Vector3(auraScale, 1f, auraScale));
            Graphics.DrawMesh(MeshPool.plane10, auraMtx, ResearcherNoteMaterials.AuraMat, 0, null, 0, auraProps);

            // 2. 盘旋于佩戴者肩畔的缩小活体笔记本（临爆时膨胀抽搐）
            float dangerShake = dangerAmt >= 0.45f ? (dangerAmt - 0.40f) * 0.14f : 0f;
            float tremorX = dangerShake * Mathf.Sin(ageSecs * 48f);
            float tremorZ = dangerShake * Mathf.Cos(ageSecs * 57f);
            float orbitX = -0.34f + Mathf.Cos(ageSecs * 1.8f) * 0.04f + tremorX;
            float orbitZ = 0.32f + Mathf.Sin(ageSecs * 2.9f) * 0.055f + tremorZ;
            float swellScale = 0.56f * (1f + dangerAmt * 0.45f + (dangerAmt >= 0.45f ? Mathf.Sin(ageSecs * 15f) * 0.12f : 0f));
            float tilt = Mathf.Sin(ageSecs * 2.2f) * (8f + dangerAmt * 16f);

            if (noteProps == null) noteProps = new MaterialPropertyBlock();
            noteProps.Clear();
            noteProps.SetColor(ResearcherNoteMaterials.PropColor, Color.white);
            noteProps.SetColor(ResearcherNoteMaterials.PropGlowColor, auraCol);
            noteProps.SetFloat(ResearcherNoteMaterials.PropAgeSecs, ageSecs);
            noteProps.SetFloat(ResearcherNoteMaterials.PropDangerAmt, dangerAmt);
            noteProps.SetFloat(ResearcherNoteMaterials.PropReadyAmt, readyAmt);

            Vector3 notePos = new Vector3(hostPos.x + orbitX, AltitudeLayer.MoteOverhead.AltitudeFor() + 0.04f, hostPos.z + orbitZ);
            Matrix4x4 noteMtx = Matrix4x4.TRS(notePos, Quaternion.AngleAxis(tilt, Vector3.up), new Vector3(swellScale, 1f, swellScale));
            Graphics.DrawMesh(MeshPool.plane10, noteMtx, ResearcherNoteMaterials.NotebookMat, 0, null, 0, noteProps);
        }
    }
}
