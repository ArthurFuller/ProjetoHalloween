using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{ 
    [SerializeField] float vel;
    [SerializeField] float jumpForce;
    [SerializeField] float fallMultiplier = 1f;
    [SerializeField] Material mat;
    float moveDirection;
    float rotatedAmount;
    bool canJump = false;
    bool fliping = false;
    int jumpCount;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        canJump = false;
        fliping = false;
    }

    
    void Update()
    {
        CallJump();
    }

    private void FixedUpdate()
    {
        Jump();
        Fall();
        Flip();
        Move();
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");

        moveDirection = x;

        rb.linearVelocity = new Vector3(x * vel, rb.linearVelocity.y, 0);
    }

    void Jump()
    {
        if (canJump)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0);
            jumpCount--;
            canJump = false;
        }
    }

    void CallJump()
    {
        if (Input.GetButtonDown("Jump") && jumpCount > 0)
        {
            canJump = true;
            fliping = true;
            rotatedAmount = 0;
        }
    }

    void Flip()
    {
        if (fliping)
        {
            float rotationStep = 500 * Time.deltaTime;

            if (moveDirection >= 0)
            {
                transform.Rotate(0, 0, -rotationStep);
            }
            else if (moveDirection < 0)
            {
                transform.Rotate(0, 0, rotationStep);
            }

            rotatedAmount += rotationStep;

            if (rotatedAmount >= 360f)
            {
                fliping = false;

                Vector3 rot = transform.eulerAngles;
                rot.z = Mathf.Round(rot.z / 360f) * 360f;
                transform.eulerAngles = rot;
            }
        }

    }

    void Fall()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Floor"))
        {
            jumpCount = 1;
        }

        if (collision.collider.CompareTag("Spikes"))
        {
            SceneManager.LoadScene("GameScene");
        }
    }

}
