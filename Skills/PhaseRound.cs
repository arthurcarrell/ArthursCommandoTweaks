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

// HIFU I used your Commando Tweaks mod to learn how to do this and Ive realised ive basically made a copy of it
// But hey, grenades exploding on impact was my idea. (Well someone else has definitely done it before)


namespace ArthursCommandoTweaks.Skills
{
    class PhaseRound
    {
        public static void Apply()
        {
            ChangeSkillDef();
            Hook();
        }

        protected static void Hook()
        {
            On.EntityStates.GenericProjectileBaseState.OnEnter += OnShoot;
        }

        private static void OnShoot(On.EntityStates.GenericProjectileBaseState.orig_OnEnter orig, EntityStates.GenericProjectileBaseState self)
        {
            if (self is EntityStates.Commando.CommandoWeapon.FireFMJ)
            {
                self.damageCoefficient = 3.6f;
            }
            orig(self);
        }

        protected static void ChangeSkillDef()
        {
            foreach (var bodyPrefab in BodyCatalog.allBodyPrefabs)
            {
                if (bodyPrefab.name != "CommandoBody") continue;

                SkillLocator skillLocator = bodyPrefab.GetComponent<SkillLocator>();

                // this is the dive, so get the utility skill family
                var secondaryFamily = skillLocator.secondary.skillFamily;

                foreach (var variant in secondaryFamily.variants)
                {
                    SkillDef skill = variant.skillDef;
                    if (skill.skillNameToken == "COMMANDO_SECONDARY_NAME") // Phase Round. TODO: Change this so its better
                    {
                        LanguageAPI.Add(skill.skillDescriptionToken, $"Fire a <style=cIsDamage>piercing</style> bullet for <style=cIsDamage>360% damage</style>. Deals <style=cIsDamage>40%</style> more damage every time it passes through an enemy.");
                    }
                }
            }
        }
    }
}
