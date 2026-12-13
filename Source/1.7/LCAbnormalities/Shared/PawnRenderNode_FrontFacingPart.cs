using LCAnomalyCore.Render;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>正面骨架的左右动作已写入关键帧，避免原版西向网格仅翻转贴图而不翻转关节。</summary>
    public class PawnRenderNode_FrontFacingPart : PawnRenderNode_StillState
    {
        public PawnRenderNode_FrontFacingPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            parms.facing = Rot4.South;
            return base.GetMesh(parms);
        }
    }
}
