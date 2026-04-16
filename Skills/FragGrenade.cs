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
    class FragGrenade
    {
        public static void Apply()
        {
            ChangeSkillDef();
            ChangeProj();
            Hook();
        }

        protected static void Hook()
        {
            On.EntityStates.GenericProjectileBaseState.OnEnter += GenericProjectileBaseState_OnEnter;
        }
        protected static void ChangeSkillDef()
        {
            foreach (var bodyPrefab in BodyCatalog.allBodyPrefabs)
            {
                if (bodyPrefab.name != "CommandoBody") continue;

                SkillLocator skillLocator = bodyPrefab.GetComponent<SkillLocator>();

                // this is the grenade, so get the special skill family
                var specialFamily = skillLocator.special.skillFamily;

                foreach (var variant in specialFamily.variants)
                {
                    SkillDef skill = variant.skillDef;
                    if (skill.skillNameToken == "COMMANDO_SPECIAL_ALT1_NAME") // Frag Grenade. TODO: Change this so its better
                    {
                        skill.keywordTokens = new string[]   { "KEYWORD_IGNITE" };
                        R2API.LanguageAPI.Add(skill.skillDescriptionToken, $"<style=cIsDamage>Ignite</style>. Throw a grenade that explodes for <style=cIsDamage>600% damage</style>. Explodes on enemy contact. Can hold up to 2.");
                    }
                }
            }
        }

        protected static void GenericProjectileBaseState_OnEnter(On.EntityStates.GenericProjectileBaseState.orig_OnEnter orig, EntityStates.GenericProjectileBaseState self)
        {
            if (self is EntityStates.Commando.CommandoWeapon.ThrowGrenade)
            {
                self.damageCoefficient = 6f;
            }
            orig(self);
        }

        protected static void ChangeProj()
        {
            // get the grenade prefab
            var grenade = ProjectileCatalog.GetProjectilePrefab(ProjectileCatalog.FindProjectileIndex("CommandoGrenadeProjectile"));

            // remove damage falloff
            var projectileImpactExplosion = grenade.GetComponent<ProjectileImpactExplosion>();
            projectileImpactExplosion.falloffModel = BlastAttack.FalloffModel.None;

            // make the grenade explode on impact
            projectileImpactExplosion.destroyOnEnemy = true;
            projectileImpactExplosion.detonateOnEnemy = true;

            // add ignite
            var projDamage = grenade.GetComponent<ProjectileDamage>();
            projDamage.damageType = DamageType.IgniteOnHit;

            // increase the size
            var collider = grenade.GetComponent<SphereCollider>();
            collider.radius *= 1.5f;

        }
    }
}
