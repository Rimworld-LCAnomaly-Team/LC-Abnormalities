using System.Collections.Generic;
using LCAbnormalities.Settings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Damage;
using LCAnomalyCore.GameComponent;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.OldBeliefAndPromise
{
    public enum OldBeliefVisualPhase
    {
        Idle = 0,
        Doing = 1,
        Success = 2,
        Fail = 3
    }
}
