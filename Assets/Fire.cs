using UnityEngine;

public class Fire : MonoBehaviour
{
    private float timeBetweenDOT = 5f;
    private float currentTimeSinceDOT = 0f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.transform.CompareTag("Player")) return;

        DOT dot = other.GetComponent<DOT>();

        dot.InitBleed(5,1,5);

    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.transform.CompareTag("Player")) return;

        currentTimeSinceDOT += Time.deltaTime;

        if(currentTimeSinceDOT > timeBetweenDOT)
        {
            DOT dot = other.GetComponent<DOT>();
            dot.InitBleed(5, 1, 5);
        }
    }
}
