using System.Collections.Generic;
using NothingThere.Comp;
using NothingThere.Things;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Render
{
    /// <summary>一无所有渲染树节点的角色分类，用于控制显隐、着色器与根节点缩放。</summary>
    public enum NothingThereRenderRole
    {
        FormRoot_Dog,
        DogPart,
        DogEye,
        FormRoot_Disguise,
        DisguiseBody,
        DisguiseSeam,
        FormRoot_Cocoon,
        CocoonPart,
        FormRoot_True,
        TruePart,
        TrueEye,
        TrueMace,
        TrueGoodbyeBlade
    }
}
