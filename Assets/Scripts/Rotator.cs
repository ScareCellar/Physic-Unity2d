using UnityEngine;
using UnityEngine.InputSystem;


public class Rotator : MonoBehaviour
{
    InputAction move;

    [SerializeField]
    float rotationSpeed = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        float rotation = move.ReadValue<float>();
        if(rotation > 1.0f)
        {
            rotation = 1.0f;
        }
        if(rotation < -1.0f)
        {
            rotation = -1.0f;
        }
        //Debug.Log($"Rotation: {rotation}");
        if (rotation != 0.0f)
        {
            Vector3 rotationV3 = new Vector3(transform.rotation.x, transform.rotation.y, transform.rotation.z);
            rotationV3.z += rotationSpeed * rotation * Time.deltaTime;
            if (rotationV3.z > 0.27f)
                rotationV3.z = 0.27f;
            if (rotationV3.z < -0.27f)
                rotationV3.z = -0.27f;
            Debug.Log(rotationV3.z);
            transform.rotation = new Quaternion(rotationV3.x, rotationV3.y, rotationV3.z, Quaternion.identity.w);
        }
    }


}
