using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputRelay : MonoBehaviour
{
    private PlayerMovement playerMovement;
    public CamTarget camTarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnMove(InputValue inputValue)
    {
        playerMovement.moveInput = inputValue.Get<Vector2>();
    }
    
    void OnCamLeft(InputValue value)
    {
        if (value.isPressed)
        {
            camTarget.RotateLeft();
        }
            
    }

    void OnCamRight(InputValue value)
    {
        if (value.isPressed)
        {
            camTarget.RotateRight();
        }
            
    }
    
}
