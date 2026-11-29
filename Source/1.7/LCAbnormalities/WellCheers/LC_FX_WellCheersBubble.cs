using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>韦尔奇优/良出罐时的碳酸气泡闪耀特效（按红/蓝/紫口味染色）。</summary>
    [StaticConstructorOnStartup]
    public class LC_FX_WellCheersBubble : Thing
    {
        private const int DurationTicks = 65;
        private static readonly Material BubbleMatPurple = MaterialPool.MatFrom("Things/Pawn/WellCheers/FX/WellCheers_Bubble", ShaderDatabase.Transparent, CompWellCheers.GetFlavorColor(WellCheersFlavor.Purple));
        private static readonly Material BubbleMatRed = MaterialPool.MatFrom("Things/Pawn/WellCheers/FX/WellCheers_Bubble", ShaderDatabase.Transparent, CompWellCheers.GetFlavorColor(WellCheersFlavor.Red));
        private static readonly Material BubbleMatBlue = MaterialPool.MatFrom("Things/Pawn/WellCheers/FX/WellCheers_Bubble", ShaderDatabase.Transparent, CompWellCheers.GetFlavorColor(WellCheersFlavor.Blue));

        private int elapsedTicks;
        private WellCheersFlavor flavor = WellCheersFlavor.Purple;

        public void SetFlavor(WellCheersFlavor value)
        {
            flavor = value;
        }

        protected override void Tick()
        {
            base.Tick();
            elapsedTicks++;
            if (elapsedTicks >= DurationTicks)
            {
                Destroy(DestroyMode.Vanish);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            Material baseMat = flavor == WellCheersFlavor.Red
                ? BubbleMatRed
                : (flavor == WellCheersFlavor.Blue ? BubbleMatBlue : BubbleMatPurple);
            if (baseMat == null)
            {
                return;
            }

            float t = Mathf.Clamp01(elapsedTicks / (float)DurationTicks);
            float alpha = t < 0.2f ? (t / 0.2f) : (1f - (t - 0.2f) / 0.8f);
            alpha = Mathf.Clamp01(alpha) * 0.58f;
            if (alpha <= 0.01f)
            {
                return;
            }

            Material faded = FadedMaterialPool.FadedVersionOf(baseMat, alpha);
            float scale = Mathf.Lerp(1.6f, 2.75f, t);
            float riseZ = Mathf.Lerp(0.05f, 0.55f, t);
            Vector3 pos = new Vector3(drawLoc.x, AltitudeLayer.MoteOverhead.AltitudeFor(), drawLoc.z + riseZ);
            Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(scale, 1f, scale * 0.65f));
            GenDraw.DrawMeshNowOrLater(MeshPool.plane10, matrix, faded, drawNow: false);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref elapsedTicks, "wcBubbleElapsedTicks", 0);
            Scribe_Values.Look(ref flavor, "wcBubbleFlavor", WellCheersFlavor.Purple);
        }
    }
}
