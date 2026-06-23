using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    private Transform camFollow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCamLeft(InputValue value)
    {
        Debug.Log("OnCamLeft");
        if (value.isPressed)
        {
            transform.Rotate(0f, -90f, 0f);
        }
    }

    void OnCamRight(InputValue value)
    {
        Debug.Log("OnCamRight");
        if (value.isPressed)
        {
            transform.Rotate(0f, 90f, 0f);
        }
    }
}
