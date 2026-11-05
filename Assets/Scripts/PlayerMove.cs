using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public InputAction move;
    public Vector2 moveInput;
    public float speed;
    private SpriteRenderer 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        move.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * speed);
        moveInput = move.ReadValue<Vector2>();
        transform.Translate(Vector3.up * moveInput.y * Time.deltaTime * speed);
    }
}
