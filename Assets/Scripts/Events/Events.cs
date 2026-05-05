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
        public static Action CollectableRecieved;
        public static Action IntelCollected;
        public static Action<int> NextWaveSetup;
        public static Func<TVStaticManager> GetTVManager;
    }

    public static class SoundEvents
    {
        public static Action<AudioClip,GameObject,Vector3,bool,float,float,float> PlaySound; //AudioClip audioClip,GameObject parent,Vector3 pos, bool attach,float volume,float minPitch,float maxPitch
        public static Action<float?,float?> AdjustMusic;
    }

    public static class PlayerEvents
    {
        public static Action PlayerDeath;
        public static Action<int,int> UpdateBullets;
        public static Func<int> GetMagazineSize;
        public static Action<int> IncrementIntel;
        
    }

    public static class GunEvents
    {
        public static Action<GameObject,Vector3> FireBullet;
    }


    public static class WaveEvents
    {
        public static Action<int> WaveEnded;
    }

    public static class UpgradeEvents
    {
        public static Action TriggerSuitcase;
        public static Action<string> GadgetSpawned;
        public static Action SpawnGadget;
        public static Action<string> TriggerUpgrade;
        public static Action<SO_UpgradeData> UpgradeChosen;
        public static Action Reroll;
        public static Func<Abilities> GetPlayerAbilities;
    }

    public static class EnemyEvents
    {
        public static Action<Vector3> EnemyDeath;
    }

    public static class UIEvents
    {
        public static Func<GameObject, bool> ActivateMenu;
        public static Action CloseMenu;

        public static Action<string> LevelSelected;
        public static Action LevelUnselected;

        public static Action CloseSettings;
        public static Action<GameObject,float, float, float> PulseOverlay;
        public static Action<bool, float> ToggleOverlay;

        public static Action<SO_BrainDialogue> StartDialogue;
    }
}
