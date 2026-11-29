using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    internal struct SodaFizzBubble
    {
        public Vector3 pos;
        public Vector3 vel;
        public float baseSize;
        public float phase;
        public float swayAmp;
        public WellCheersFlavor flavor;
    }
}
