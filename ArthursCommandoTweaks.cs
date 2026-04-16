using BepInEx;
using UnityEngine;
namespace ArthursCommandoTweaks 
{

    [BepInPlugin("com.asteristired.commandotweaks", "Arthurs Commando Tweaks", "1.1.1")]

    public class ArthurCommandoTweaks : BaseUnityPlugin
    {
        public void Awake()
        {
            RoR2.RoR2Application.onLoad += OnLoad;
        }

        public void OnLoad()
        {
            Skills.FragGrenade.Apply();
            Skills.TacticalDive.Apply();
            Skills.PhaseRound.Apply();
            Skills.SuppressiveFire.Apply();
        }
    }
}