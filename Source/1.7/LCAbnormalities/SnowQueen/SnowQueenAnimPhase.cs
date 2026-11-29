using System.Collections.Generic;
using System.Linq;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    public enum SnowQueenAnimPhase
    {
        Idle,
        Work,
        KissFirst,
        KissSecond,
        KissThird,
        Duel,
        DuelWin
    }
}
