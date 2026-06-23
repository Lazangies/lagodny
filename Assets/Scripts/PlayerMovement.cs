using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public Vector2 moveInput;
    public float moveSpeed;
    public float maxSpeed;
    public float rotateSpeed;
    public Transform cameraTransform;
    private Rigidbody playerRb;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        playerRb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        MovePlayer();
        SpeedControl();
        RotatePlayer();
    }

    void MovePlayer()
    {
        Vector3 input = new Vector3(moveInput.x, 0, moveInput.y);
        
        Quaternion camYaw = Quaternion.Euler(0, cameraTransform.eulerAngles.y, 0);
        Vector3 movement = camYaw * input;

        playerRb.AddForce(movement * moveSpeed);
    }

    void SpeedControl()
    {
        playerRb.linearVelocity = Vector3.ClampMagnitude(playerRb.linearVelocity, maxSpeed);
    }

    void RotatePlayer()
    {
        Vector3 torque = new Vector3(0, moveInput.x, 0);
        playerRb.AddTorque(torque * rotateSpeed);
    }
}
