using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{

    [SerializeField] float vel;
    [SerializeField] float jumpForce;
    [SerializeField] float fallMultiplier = 1f;
    [SerializeField] float flipSpeed = 180f;
    [SerializeField] Material mat;
    bool jumpResquest = false;
    bool fliping = false;
    int jumpCount;
    float rotatedAmount;
    float moveDirection;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jumpCount = 1;
        mat.DOColor(Color.white, 0.0f);
    }

    // Update is called once per frame
    void Update()
    {       
        ChangeScale();
        JumpRequest();       
    }

    private void FixedUpdate()
    {
        Jump();
        Move();
        Fall();
        Flip();
    }

    public void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        moveDirection = x;
        Vector3 direction = new Vector3(x, 0, z).normalized;
        rb.linearVelocity = new Vector3(direction.x * vel, rb.linearVelocity.y, direction.z * vel);
    }

    public void JumpRequest()
    {
        if (Input.GetButtonDown("Jump") && jumpCount > 0)
        {
            jumpResquest = true;
            fliping = true;
            rotatedAmount = 0f;
        }
    }

    public void Jump()
    {
        if (jumpResquest)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0);
            jumpCount--;
            jumpResquest = false;
        }
    }

    private void Fall()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            jumpCount = 1;
        }
    }

    public void Flip()
    {
        if (fliping)
        {
            float rotationStep = 200 * Time.deltaTime;

            if (moveDirection >= 0)
            {
                transform.Rotate(0, 0, -rotationStep);
            }
            else if (moveDirection < 0)
            {
                transform.Rotate(0, 0, rotationStep);
            }

            rotatedAmount += rotationStep;

            if (rotatedAmount >= 180f)
            {
                fliping = false;

                Vector3 rot = transform.eulerAngles;
                rot.z = Mathf.Round(rot.z / 180f) * 180f;
                transform.eulerAngles = rot;
            }  
        }
    }

    public void ChangeScale()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            //transform.DOScale(new Vector3(2, 2, 2), 2.0f).SetEase(Ease.InBounce);
            // Grab a free Sequence to use
            Sequence mySequence = DOTween.Sequence();
            // Add a movement tween at the beginning
            mySequence.Append(mat.DOColor(Color.blue, 1.0f));
            mySequence.Append(transform.DOScaleY(2.0f, 2.0f).SetEase(Ease.InBounce));



        }

    }
}
