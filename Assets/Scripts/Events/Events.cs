using System;
using UnityEngine;
public class Events : MonoBehaviour
{
    public static class PlayerEvents
    {
        public static Action PlayerDeath;

    }

    public static class WaveEvents
    {
        public static Action<int> WaveEnded;
    }

    public static class EnemyEvents
    {
        public static Action EnemyDeath;
    }
}
