using System;
using System.Collections.Generic;
using BurrowingHeaven.Render;
using RimWorld;
using UnityEngine;
using Verse;

namespace BurrowingHeaven.Things
{
    /// <summary>
    /// 受害者头部在 PawnRenderTree 中的单个可见图层快照（头部相对坐标系，兼容 HAR 等扩展图层）。
    /// </summary>
    public class HangingHeadLayerRecord : IExposable
    {
        public string texPath;
        public string maskPath;
        public bool isMulti = true;
        public string shaderTypeDefName;
        public string shaderPath;
        public Color color = Color.white;
        public Color colorTwo = Color.white;
        public bool isSkinLayer;
        public Vector2 localOffsetXZ = Vector2.zero;
        public float localAngleY;
        public Vector2 localScale = Vector2.one;
        public Vector2 meshSize = Vector2.one;
        public bool flipMesh;
        public float relativeY;
        public int captureOrder;

        public void ExposeData()
        {
            Scribe_Values.Look(ref texPath, "texPath");
            Scribe_Values.Look(ref maskPath, "maskPath");
            Scribe_Values.Look(ref isMulti, "isMulti", true);
            Scribe_Values.Look(ref shaderTypeDefName, "shaderTypeDefName");
            Scribe_Values.Look(ref shaderPath, "shaderPath");
            Scribe_Values.Look(ref color, "color", Color.white);
            Scribe_Values.Look(ref colorTwo, "colorTwo", Color.white);
            Scribe_Values.Look(ref isSkinLayer, "isSkinLayer", false);
            Scribe_Values.Look(ref localOffsetXZ, "localOffsetXZ", Vector2.zero);
            Scribe_Values.Look(ref localAngleY, "localAngleY", 0f);
            Scribe_Values.Look(ref localScale, "localScale", Vector2.one);
            Scribe_Values.Look(ref meshSize, "meshSize", Vector2.one);
            Scribe_Values.Look(ref flipMesh, "flipMesh", false);
            Scribe_Values.Look(ref relativeY, "relativeY", 0f);
            Scribe_Values.Look(ref captureOrder, "captureOrder", 0);
        }
    }
}
