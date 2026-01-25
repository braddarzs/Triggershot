using UnityEngine;

public class ShaderGraphUnscaledTime : MonoBehaviour
{
    static readonly int UnscaledTimeId = Shader.PropertyToID("_UnscaledTime");

    void Update()
    {
        Shader.SetGlobalFloat(UnscaledTimeId, Time.unscaledTime);
    }
}