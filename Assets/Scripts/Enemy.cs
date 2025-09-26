using Pathfinding;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public AIDestinationSetter destinationSetter;

    private void Start()
    {
        destinationSetter.target = GameObject.FindGameObjectWithTag("Player").transform;
    }


}
