using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    public enum LittleRedActionState
    {
        None,
        DashAttack,
        AttackAxe,
        AttackAxePower,
        AttackAxeThrow,
        AttackGun,
        AttackGunMove
    }
}
