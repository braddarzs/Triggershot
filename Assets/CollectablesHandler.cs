using System.Collections;
using UnityEngine;

public class CollectablesHandler : MonoBehaviour
{

    [SerializeField] CollectableIcon[] collectables;
    [SerializeField] float timeBetweenCollectableReveal;

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    public void Init(SelectScreenSO selectScreenSO)
    {
        StartCoroutine(CollectablesRoutine(selectScreenSO.collectableCount,selectScreenSO.collectableId));
    }

    private IEnumerator CollectablesRoutine(int collectableCount,string collectableId)
    {
        for (int i = 0; i < collectableCount; i++)
        {
            yield return new WaitForSeconds(timeBetweenCollectableReveal);

            collectables[i].CollectableReveal(collectableId);
        }
    }

}
