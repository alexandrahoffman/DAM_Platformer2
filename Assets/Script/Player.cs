
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Vector2 speed;
    public float jumpForce = 400;
    public Rigidbody2D body2d;
    public Animator animator2d;
    public SpriteRenderer spriteRenderer;

    Vector2 currentSpeed;
    bool isGrounded = false;

    /*public GameObject piattaforma;*/
    private void Awake()
    {

    }
    void Start()
    {
        /*body2d.AddForceY(200);*/
    }


    void Update()
    {

        /* if (transform.position.x > 2)
             piattaforma.SetActive(false);*/
        /*Vector3 posizione = transform.position;
        posizione.x += speedX * Time.deltaTime;
        transform.position = posizione;*/
    }
    public void PlayerInput_Move(InputAction.CallbackContext callback)
    {
        Vector2 input = callback.ReadValue<Vector2>();
        currentSpeed = new Vector2(input.x * speed.x, 0);
        /*Debug.Log("Movimento");*/
    }
    public void PlayerInput_Jump(InputAction.CallbackContext callback)
    {
        if (callback.performed)
        {
            Debug.Log("Salto premuto: " + isGrounded);

            if (isGrounded)
            {
                body2d.AddForce(new Vector2(0, jumpForce));
            }
           
        }
}
    public void SetGrounded(bool _isGrounded)
    {
        isGrounded = _isGrounded;
        Debug.Log("Grounded: " + isGrounded);
    }
    private void FixedUpdate()
    {
        body2d.linearVelocityX = currentSpeed.x;
        animator2d.SetFloat("SpeedX", currentSpeed.x);
        animator2d.SetBool("IsGrounded", isGrounded);
        
        if (Mathf.Abs(currentSpeed.x) > 0.1)
        { 
        bool facingLeft = currentSpeed.x < 0;
        spriteRenderer.flipX = facingLeft;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }

}
