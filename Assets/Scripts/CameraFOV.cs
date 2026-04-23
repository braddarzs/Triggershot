using UnityEngine;

public class CameraFOV : MonoBehaviour
{

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = GetComponent<Camera>();
    }



    private void Update()
    {
        mainCamera.fieldOfView = ES3.Load<int>("FOV",90);
    }
}
