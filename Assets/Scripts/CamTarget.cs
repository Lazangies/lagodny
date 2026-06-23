using UnityEngine;
using UnityEngine.InputSystem;

// On CamTarget — no PlayerInput component needed here at all
public class CamTarget : MonoBehaviour
{
    private Transform player;
    public float rotationSmoothSpeed = 5f;
    private Quaternion targetRotation;

    void Start()
    {
        targetRotation = transform.rotation;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void LateUpdate()
    {
        transform.position = player.position;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothSpeed * Time.deltaTime);
    }

    public void RotateLeft()
    {
        targetRotation *= Quaternion.Euler(0f, -90f, 0f);
    }

    public void RotateRight()
    {
        targetRotation *= Quaternion.Euler(0f, 90f, 0f);
    }
}
