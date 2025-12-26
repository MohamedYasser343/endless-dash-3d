using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 6;
    public float horizontalSpeed = 3;
    public float rightLimit = 4f;
    public float leftLimit = -4f;
    public float jumpForce = 10f;
    public float gravity = -20f;

    private float verticalVelocity = 0f;
    private bool isGrounded = true;

    void Update()
    {
        transform.Translate(Vector3.forward * playerSpeed * Time.deltaTime, Space.World);
        
        // Apply gravity
        if (!isGrounded)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        else
        {
            verticalVelocity = 0f;
        }

        // Apply vertical movement
        transform.Translate(Vector3.up * verticalVelocity * Time.deltaTime, Space.World);

        // Check if grounded
        if (transform.position.y <= 0f)
        {
            Vector3 pos = transform.position;
            pos.y = 0f;
            transform.position = pos;
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
        
        if (Keyboard.current != null)
        {
            // Jump
            if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
            {
                verticalVelocity = jumpForce;
                isGrounded = false;
            }

            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            {
                if (transform.position.x > leftLimit)
                {
                    transform.Translate(Vector3.left * horizontalSpeed * Time.deltaTime);
                }
            }
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            {
                if (transform.position.x < rightLimit)
                {
                    transform.Translate(Vector3.right * horizontalSpeed * Time.deltaTime);
                }
            }
        }
    }
}
