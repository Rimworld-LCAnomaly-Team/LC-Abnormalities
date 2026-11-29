using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Ppodae
{
    public class PawnRenderNodeWorker_PpodaePart : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms)) return false;

            PawnRenderNodeProperties_PpodaePart p = (node as PawnRenderNode_PpodaePart)?.PartProps;
            if (p == null) return false;
            if (p.IsGroupRoot) return true;

            CompPpodae comp = PawnRenderNode_PpodaePart.GetPpodaeComp(parms.pawn);
            bool frenzy = !parms.Portrait && !PawnRenderNode_PpodaePart.IsHeldOnPlatform(parms.pawn) && comp != null && comp.Escaped;

            if (p.formGroup == "Puppy" && frenzy) return false;
            if (p.formGroup == "Frenzy" && !frenzy) return false;

            if (p.role == "Ppodae_Frenzy_Twinkle")
            {
                int cyc = ((Find.TickManager?.TicksGame ?? 0) + (parms.pawn?.thingIDNumber ?? 0) * 17) % 140;
                if (cyc >= 126 && cyc <= 136) return false;
            }

            return true;
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            if (node is PawnRenderNode_PpodaePart pNode)
            {
                string path = pNode.ResolveDynamicTexPath(parms);
                Graphic g = pNode.GetCachedGraphic(path);
                if (g != null)
                {
                    PawnDrawParms matParms = parms;
                    matParms.facing = Rot4.South;
                    Material mat = g.NodeGetMat(matParms);
                    if (mat != null && !parms.Portrait && parms.flags.FlagSet(PawnRenderFlags.Invisible))
                    {
                        mat = InvisibilityMatPool.GetInvisibleMat(mat);
                    }
                    if (mat != null) return mat;
                }
            }
            parms.facing = Rot4.South;
            return base.GetMaterial(node, parms);
        }

        public override Vector3 OffsetFor(PawnRenderNode node, PawnDrawParms parms, out Vector3 pivot)
        {
            Vector3 offset = base.OffsetFor(node, parms, out pivot);
            PawnRenderNodeProperties_PpodaePart p = (node as PawnRenderNode_PpodaePart)?.PartProps;
            if (p == null) return offset;

            if (p.IsGroupRoot && !parms.Portrait && PawnRenderNode_PpodaePart.IsHeldOnPlatform(parms.pawn))
            {
                offset += p.containedOffset;
            }
            else if (PawnRenderNode_PpodaePart.ShouldFlipHorizontal(parms))
            {
                offset.x = -offset.x;
                pivot.x = -pivot.x;
            }
            return offset;
        }

        public override Quaternion RotationFor(PawnRenderNode node, PawnDrawParms parms)
        {
            float angle = node.DebugAngleOffset;
            if (node.Props.drawData != null)
            {
                angle += node.Props.drawData.RotationOffsetForRot(parms.facing);
            }
            if (!parms.flags.FlagSet(PawnRenderFlags.Portrait) && node.TryGetAnimationRotation(parms, out float animRot))
            {
                angle += animRot;
            }
            if (PawnRenderNode_PpodaePart.ShouldFlipHorizontal(parms))
            {
                angle = -angle;
            }
            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            Vector3 scale = base.ScaleFor(node, parms);
            PawnRenderNodeProperties_PpodaePart p = (node as PawnRenderNode_PpodaePart)?.PartProps;
            if (p != null && p.IsGroupRoot)
            {
                CompPpodae comp = PawnRenderNode_PpodaePart.GetPpodaeComp(parms.pawn);
                float target;
                if (parms.Portrait) target = p.portraitScale;
                else if (!PawnRenderNode_PpodaePart.IsHeldOnPlatform(parms.pawn) && comp != null && comp.Escaped) target = p.frenzyScale;
                else target = p.containedScale;

                if (!Mathf.Approximately(target, 1f))
                {
                    scale.x *= target;
                    scale.z *= target;
                }
            }
            return scale;
        }
    }
}
