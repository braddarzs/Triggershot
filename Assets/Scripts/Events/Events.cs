using System;
using UnityEngine;
using UnityEngine.Rendering;
public class Events : MonoBehaviour
{
    public static class GameEvents
    {
        public static Action GamePaused;
        public static Action GameResumed;
        public static Action<GameObject,int,int> EntityHeathUpdate;
        public static Action<VolumeProfile,int> AddVolume;
        public static Action<int> ExitEnabled;
        public static Action PlayerExit;
    }

    public static class UIEvents
    {
        public static Action CloseSettings;
    }

    public static class ParticleEvents
    {
        public static Action<GameObject,GameObject,Vector3,bool,float> SpawnParticle;
    }

    public static class SoundEvents
    {
        public static Action<AudioClip,GameObject,Vector3,bool,float,float,float> PlaySound;
        public static Action<float,float?> AdjustMusic;
    }

    public static class PlayerEvents
    {
        public static Action PlayerDeath;
        public static Action<int,int> UpdateBullets;
        public static Func<int> GetMagazineSize;
        public static Action<int> IncrementIntel;
        
    }

    public static class WaveEvents
    {
        public static Action<int> WaveEnded;
    }

    public static class UpgradeEvents
    {
        public static Action TriggerSuitcase;
        public static Action<string> TriggerUpgrade;
        public static Action<SO_UpgradeData> UpgradeChosen;
    }

    public static class EnemyEvents
    {
        public static Action EnemyDeath;
    }

    public static class UiEvents
    {
        public static Func<GameObject, bool> ActivateMenu;
        public static Action CloseMenu;

        public static Action<string> LevelSelected;
        public static Action LevelUnselected;
    }
}
