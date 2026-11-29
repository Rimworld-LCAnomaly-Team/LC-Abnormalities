using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    public class Projectile_MagicBullet : Projectile_PiercingMagicBulletBase
    {
        public Projectile_MagicBullet()
        {
            configuredBeamWidth = 0.72f;
        }
    }
}
