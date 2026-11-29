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
    public class CompProperties_LittleRedRidingHoodedMercenary : CompProperties_LCAbnormality
    {
        public int hireCostPeBox = 15;
        public int shotgunCooldownTicks = 135;
        public int meleeCooldownTicks = 75;
        public int axeThrowCooldownTicks = 260;
        public float shotgunRange = 14f;
        public float axeThrowMinRange = 4.5f;
        public float axeThrowMaxRange = 14.5f;
        public float shotgunDamage = 20f;
        public float meleeDamage = 26f;
        public float axeThrowDamage = 24f;
        public int hiredIdleReturnTicks = 300;

        public CompProperties_LittleRedRidingHoodedMercenary()
        {
            compClass = typeof(CompLittleRedRidingHoodedMercenary);
        }
    }
}
