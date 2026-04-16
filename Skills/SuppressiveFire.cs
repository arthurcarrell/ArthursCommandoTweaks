using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RoR2.Projectile;
using RoR2;
using RoR2.Skills;
using R2API.Utils;
using R2API;
using UnityEngine;
using BepInEx;

namespace ArthursCommandoTweaks.Skills
{
    class SuppressiveFire
    {
        public static void Apply()
        {
            Hook();
        }

        protected static void Hook()
        {
            On.EntityStates.Commando.CommandoWeapon.FireBarrage.OnEnter += FireBarrage_OnEnter;
        }

        private static void FireBarrage_OnEnter(On.EntityStates.Commando.CommandoWeapon.FireBarrage.orig_OnEnter orig, EntityStates.Commando.CommandoWeapon.FireBarrage self)
        {
            EntityStates.Commando.CommandoWeapon.FireBarrage.baseBulletCount = 8;
            orig(self);
        }
    }
}
