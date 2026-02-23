using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_MovementEventsChannel", menuName = "Events/MovementEventsChannel")]
public class SO_MovementEventsChannel : ScriptableObject
{
    public Action<float> OnDash; //Cooldown
    public Action<float> OnSlide; //Cooldown
}
