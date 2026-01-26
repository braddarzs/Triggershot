using System.Collections;
using UnityEngine;

public class CollectablesHandler : MonoBehaviour
{

    [SerializeField] CollectableIcon[] collectables;
    [SerializeField] float timeBetweenCollectableReveal;

    public void Init()
    {
        StartCoroutine(CollectablesRoutine());
    }

    private IEnumerator CollectablesRoutine()
    {
        for (int i = 0; i < collectables.Length; i++)
        {
            yield return new WaitForSeconds(timeBetweenCollectableReveal);

            collectables[i].CollectableReveal();
        }
    }

}
