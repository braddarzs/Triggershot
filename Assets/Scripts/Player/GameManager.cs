using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController playerController;

    public List<GameObject> enemies;

    public List<GameObject> difficulty1Enemies;
    public List<GameObject> difficulty2Enemies;
    public List<GameObject> difficulty3Enemies;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}