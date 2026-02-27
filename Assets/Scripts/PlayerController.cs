using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 10f;
    public float gravityMultiplier = 1f;

    public bool isGameOver = false;

    private Rigidbody rb;
    private InputAction jumpAction;

    public bool isGrounded = false;
    public int jumpCount = 0;

    void Awake()
    {
        isGameOver = false;
        rb = GetComponent<Rigidbody>();
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity *= gravityMultiplier;
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.triggered && (isGrounded == true || jumpCount <= 1))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            jumpCount++;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("hit " + collision.gameObject.name);
        //if (collision.gameObject.tag == "Ground")
        if (collision.gameObject.CompareTag ("Ground"))
        {
            isGrounded = true;
            jumpCount = 0;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("GAME OVER");
            isGameOver = true;
            //Time.timeScale = 0f;
        }
    }
}
