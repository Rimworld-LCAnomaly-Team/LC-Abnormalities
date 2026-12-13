using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    public class PawnRenderNode_CroppedSpasticPart : PawnRenderNode_Spastic
    {
        private readonly AbnormalityPartMesh partMesh;

        public PawnRenderNode_CroppedSpasticPart(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
            partMesh = AbnormalityPartMesh.Bind(meshSet, props.texPath);
        }

        public override Mesh GetMesh(PawnDrawParms parms)
        {
            Mesh original = base.GetMesh(parms);
            return partMesh?.Match(original) ?? original;
        }
    }
}
