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
    class TacticalDive
    {
        public static void Apply()
        {
            ChangeSkillDef();
            Hook();
        }

        protected static void Hook()
        {
            On.EntityStates.Commando.DodgeState.OnEnter += OnDodgeStateEnter;
        }

        private static void OnDodgeStateEnter(On.EntityStates.Commando.DodgeState.orig_OnEnter orig, EntityStates.Commando.DodgeState self)
        {
            CharacterBody body = self.outer.GetComponent<CharacterBody>();
            body.AddTimedBuff(RoR2Content.Buffs.ArmorBoost, self.duration);
            orig(self);
        }

        protected static void ChangeSkillDef()
        {
            foreach (var bodyPrefab in BodyCatalog.allBodyPrefabs)
            {
                if (bodyPrefab.name != "CommandoBody") continue;

                SkillLocator skillLocator = bodyPrefab.GetComponent<SkillLocator>();

                // this is the dive, so get the utility skill family
                var utilityFamily = skillLocator.utility.skillFamily;

                foreach (var variant in utilityFamily.variants)
                {
                    SkillDef skill = variant.skillDef;
                    if (skill.skillNameToken == "COMMANDO_UTILITY_NAME") // Tactical Dive. TODO: Change this so its better
                    {
                        LanguageAPI.Add(skill.skillDescriptionToken, $"<style=cIsUtility>Roll</style> a short distance. You gain <style=cIsUtility>armor while rolling</style>.");
                        skill.baseRechargeInterval = 3f;
                    }
                }
            }
        }
    }
}
