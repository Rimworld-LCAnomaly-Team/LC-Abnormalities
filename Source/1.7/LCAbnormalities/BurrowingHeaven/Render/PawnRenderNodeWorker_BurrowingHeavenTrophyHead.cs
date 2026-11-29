using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BurrowingHeaven.Things;
using RimWorld;
using UnityEngine;
using Verse;

namespace BurrowingHeaven.Render
{
    public class PawnRenderNodeWorker_BurrowingHeavenTrophyHead : PawnRenderNodeWorker
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!base.CanDrawNow(node, parms))
                return false;

            if (!(node is PawnRenderNode_BurrowingHeavenTrophyHead trophyNode))
                return false;

            HangingHeadRecord rec = trophyNode.GetRecord(parms.pawn);
            if (rec == null)
                return false;

            if (rec.HasUsableCapturedLayers)
                return trophyNode.Props.layerKind == BurrowingHeavenTrophyLayerKind.Head;

            return trophyNode.PrimaryGraphic != null;
        }

        public override void AppendDrawRequests(PawnRenderNode node, PawnDrawParms parms, List<PawnGraphicDrawRequest> requests)
        {
            if (node is PawnRenderNode_BurrowingHeavenTrophyHead trophyNode
                && trophyNode.Props.layerKind == BurrowingHeavenTrophyLayerKind.Head)
            {
                HangingHeadRecord rec = trophyNode.GetRecord(parms.pawn);
                if (rec != null && rec.HasUsableCapturedLayers)
                {
                    requests.Add(new PawnGraphicDrawRequest(node));
                    return;
                }
            }

            base.AppendDrawRequests(node, parms, requests);
        }

        public override void PostDraw(PawnRenderNode node, PawnDrawParms parms, Mesh mesh, Matrix4x4 matrix)
        {
            base.PostDraw(node, parms, mesh, matrix);

            if (!(node is PawnRenderNode_BurrowingHeavenTrophyHead trophyNode)
                || trophyNode.Props.layerKind != BurrowingHeavenTrophyLayerKind.Head)
                return;

            HangingHeadRecord rec = trophyNode.GetRecord(parms.pawn);
            if (rec == null || !rec.HasUsableCapturedLayers)
                return;

            List<ResolvedTrophyLayer> layers = rec.GetCompositeLayers();
            if (layers == null || layers.Count == 0)
                return;

            bool drawInvisible = !parms.Portrait && parms.flags.FlagSet(PawnRenderFlags.Invisible);
            MaterialPropertyBlock block = node.MatPropBlock;

            for (int i = 0; i < layers.Count; i++)
            {
                ResolvedTrophyLayer layer = layers[i];
                if (layer.material == null || layer.mesh == null)
                    continue;

                Material mat = drawInvisible ? InvisibilityMatPool.GetInvisibleMat(layer.material) : layer.material;
                if (mat == null)
                    continue;

                Matrix4x4 layerMatrix = matrix * layer.localXZMatrix;
                layerMatrix.m13 += layer.subAltitude;

                Color tintColor = parms.Statue && parms.statueColor.HasValue
                    ? parms.statueColor.Value
                    : parms.tint * mat.color;

                if (block != null)
                {
                    block.Clear();
                    block.SetColor(ShaderPropertyIDs.Color, tintColor);
                    GenDraw.DrawMeshNowOrLater(layer.mesh, layerMatrix, mat, parms.DrawNow, block);
                    block.Clear();
                }
                else
                {
                    GenDraw.DrawMeshNowOrLater(layer.mesh, layerMatrix, mat, parms.DrawNow);
                }
            }
        }

        protected override Material GetMaterial(PawnRenderNode node, PawnDrawParms parms)
        {
            parms.facing = Rot4.South;
            return base.GetMaterial(node, parms);
        }

        public override Vector3 OffsetFor(PawnRenderNode node, PawnDrawParms parms, out Vector3 pivot)
        {
            pivot = Vector3.zero;
            if (!(node is PawnRenderNode_BurrowingHeavenTrophyHead trophyNode))
                return Vector3.zero;

            switch (trophyNode.Props.layerKind)
            {
                case BurrowingHeavenTrophyLayerKind.Head:
                    return trophyNode.Props.localOffset;
                case BurrowingHeavenTrophyLayerKind.NeckBlood:
                    return new Vector3(0f, 0f, -0.24f);
                case BurrowingHeavenTrophyLayerKind.Beard:
                {
                    HangingHeadRecord rec = trophyNode.GetRecord(parms.pawn);
                    HeadTypeDef ht = rec?.headTypeDef;
                    Vector3 off = Vector3.zero;
                    if (ht != null)
                    {
                        off += ht.beardOffset;
                        if (rec.beardDef != null)
                        {
                            off += rec.beardDef.GetOffset(ht, Rot4.South);
                        }
                    }
                    return off;
                }
                case BurrowingHeavenTrophyLayerKind.Hair:
                default:
                    return Vector3.zero;
            }
        }

        public override Quaternion RotationFor(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!(node is PawnRenderNode_BurrowingHeavenTrophyHead trophyNode))
                return Quaternion.identity;

            if (trophyNode.Props.layerKind != BurrowingHeavenTrophyLayerKind.Head)
                return Quaternion.identity;

            HangingHeadRecord rec = trophyNode.GetRecord(parms.pawn);
            float angle = rec != null ? rec.tiltAngle : trophyNode.Props.defaultTiltAngle;
            return Quaternion.AngleAxis(angle, Vector3.up);
        }

        public override Vector3 ScaleFor(PawnRenderNode node, PawnDrawParms parms)
        {
            if (!(node is PawnRenderNode_BurrowingHeavenTrophyHead trophyNode))
                return Vector3.one;

            switch (trophyNode.Props.layerKind)
            {
                case BurrowingHeavenTrophyLayerKind.Head:
                {
                    float s = trophyNode.Props.headScale;
                    return new Vector3(s, 1f, s);
                }
                case BurrowingHeavenTrophyLayerKind.NeckBlood:
                    return new Vector3(0.62f, 1f, 0.62f);
                case BurrowingHeavenTrophyLayerKind.Beard:
                case BurrowingHeavenTrophyLayerKind.Hair:
                default:
                    return Vector3.one;
            }
        }
    }
}
