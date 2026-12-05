using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoving : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private Vector2 moveInput;
    public float moveSpeed = 5f;

    public GameManager gameManager;

    // Update is called once per frame
    public void Move(InputAction.CallbackContext context)
{
    moveInput = context.ReadValue<Vector2>();
}
    public void Menu(InputAction.CallbackContext context)
{
    if (context.performed)
    {
        gameManager.EnterMenu();
    }
}
    public void ExitMenu(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            gameManager.ExitMenu();
        }
    }

    private void Update()
    {
        Vector3 move = new Vector3(
            moveInput.x,
            moveInput.y,
            0f
        );

        transform.Translate(
            move * moveSpeed * Time.deltaTime,
            Space.World
        );
    }
}
