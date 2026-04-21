using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallSpawner : MonoBehaviour
{
    [SerializeField]
    Transform spawnPoint;

    [SerializeField]
    GameObject spawnObject;

    InputAction action;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("I Exist");
        action = InputSystem.actions.FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Hello There!");
        if (action.WasReleasedThisDynamicUpdate())
        {
            Debug.Log("Spawning Ball");
            Instantiate(spawnObject, spawnPoint);
        }
    }
}
