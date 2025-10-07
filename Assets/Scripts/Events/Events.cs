using System;
using UnityEngine;
public class Events : MonoBehaviour
{
    public static class GameEvents
    {
        public static Action GamePaused;
        public static Action GameResumed;
        public static Action<GameObject,int,int> EntityHeathUpdate;
    }

    public static class SoundEvents
    {
        public static Action<AudioClip,GameObject,bool,float,float,float> PlaySound;
        public static Action<float,float> AdjustMusic;
    }

    public static class PlayerEvents
    {
        public static Action PlayerDeath;
        public static Action<int> UpdateBullets;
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
        public static Action TriggerUpgrade;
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
    }
}
