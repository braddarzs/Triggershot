using System.Collections.Generic;
using UnityEngine;

public class BulletCondition : MonoBehaviour
{
    [HideInInspector]
    public List<GameObject> targetsHit;
    [HideInInspector]
    public int targetsPierced = 0;
}
