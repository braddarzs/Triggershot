using UnityEngine;

public class AttackRange : MonoBehaviour
{

    [SerializeField] string tagToAttack;

    public bool inRange = false;

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.CompareTag(tagToAttack))
        {
            inRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.CompareTag(tagToAttack))
        {
            inRange = false;
        }
    }
}
