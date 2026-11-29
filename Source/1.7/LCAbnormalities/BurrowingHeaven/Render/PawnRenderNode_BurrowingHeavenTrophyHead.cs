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
    public class PawnRenderNode_BurrowingHeavenTrophyHead : PawnRenderNode
    {
        public new PawnRenderNodeProperties_BurrowingHeavenTrophyHead Props =>
            (PawnRenderNodeProperties_BurrowingHeavenTrophyHead)props;

        public PawnRenderNode_BurrowingHeavenTrophyHead(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public HangingHeadRecord GetRecord(Pawn pawn)
        {
            return (pawn as LC_BurrowingHeavenPawn)?.SelfEntityComp?.GetHangingHead(Props.slotIndex);
        }

        public override bool FlipGraphic(PawnDrawParms parms)
        {
            return false;
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            return meshSet?.MeshAt(Rot4.South);
        }

        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            HangingHeadRecord rec = GetRecord(pawn);
            HeadTypeDef ht = rec?.headTypeDef ?? HeadTypeDefOf.Skull;

            switch (Props.layerKind)
            {
                case BurrowingHeavenTrophyLayerKind.Head:
                    return MeshPool.GetMeshSetForSize(1.5f, 1.5f);
                case BurrowingHeavenTrophyLayerKind.NeckBlood:
                    return MeshPool.GetMeshSetForSize(1.0f, 1.0f);
                case BurrowingHeavenTrophyLayerKind.Hair:
                    return MeshPool.GetMeshSetForSize(ht.hairMeshSize.x, ht.hairMeshSize.y);
                case BurrowingHeavenTrophyLayerKind.Beard:
                    return MeshPool.GetMeshSetForSize(ht.beardMeshSize.x, ht.beardMeshSize.y);
                default:
                    return base.MeshSetFor(pawn);
            }
        }

        protected override IEnumerable<Graphic> GraphicsFor(Pawn pawn)
        {
            if (HasGraphic(pawn))
            {
                Graphic graphic = GraphicFor(pawn);
                if (graphic != null)
                {
                    yield return graphic;
                }
            }
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            HangingHeadRecord rec = GetRecord(pawn);
            if (rec == null || rec.HasUsableCapturedLayers)
                return null;

            switch (Props.layerKind)
            {
                case BurrowingHeavenTrophyLayerKind.Head:
                {
                    HeadTypeDef ht = rec.headTypeDef ?? HeadTypeDefOf.Skull;
                    if (ht.graphicPath.NullOrEmpty())
                        return null;

                    Color deadSkin = Color.Lerp(rec.skinColor, TrophyHeadRenderHelper.DeadSkinTargetTint, 0.28f);
                    Shader shader = ht == HeadTypeDefOf.Skull ? ShaderDatabase.Cutout : ShaderDatabase.CutoutSkin;
                    return GraphicDatabase.Get<Graphic_Multi>(ht.graphicPath, shader, Vector2.one, deadSkin);
                }
                case BurrowingHeavenTrophyLayerKind.NeckBlood:
                    return GraphicDatabase.Get<Graphic_Single>(TrophyHeadRenderHelper.NeckBloodTexPath, ShaderDatabase.Cutout, Vector2.one, Color.white);
                case BurrowingHeavenTrophyLayerKind.Hair:
                {
                    if (rec.hairDef == null || rec.hairDef.noGraphic || rec.hairDef.texPath.NullOrEmpty())
                        return null;

                    Shader shader = rec.hairDef.overrideShaderTypeDef?.Shader ?? ShaderDatabase.CutoutHair;
                    return GraphicDatabase.Get<Graphic_Multi>(rec.hairDef.texPath, shader, Vector2.one, rec.hairColor);
                }
                case BurrowingHeavenTrophyLayerKind.Beard:
                {
                    if (rec.beardDef == null || rec.beardDef.noGraphic || rec.beardDef.texPath.NullOrEmpty())
                        return null;

                    Shader shader = rec.beardDef.overrideShaderTypeDef?.Shader ?? ShaderDatabase.CutoutHair;
                    return GraphicDatabase.Get<Graphic_Multi>(rec.beardDef.texPath, shader, Vector2.one, rec.hairColor);
                }
                default:
                    return null;
            }
        }
    }
}
