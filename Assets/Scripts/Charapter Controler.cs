using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Processors;
using UnityEngine.UIElements;

public class CharapterControler : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;

    public InputActionReference moveAction;
    private Vector2 moveInput;

    public float JSpeed;
    public InputActionReference jump;

    public Transform groundcheck;
    public float groundRadius;
    public LayerMask groundLayer;
    private bool isGrounded;

    public Animator anim;

    public InputActionReference overkill;
    public bool isDead = false;


    public InputActionReference shoot;   //tarer el controlador del boton
    public GameObject bullet;
    public Transform bulletPosition;

    public int life;
    private void OnEnable()
    {
        moveAction.action.Enable();
        jump.action.Enable(); shoot.action.Enable();

    }
    private void OnDisable() { moveAction.action.Disable(); jump.action.Disable(); shoot.action.Disable(); }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();


    }

    void Update()
    {

        moveInput = moveAction.action.ReadValue<Vector2>();
        rb.linearVelocityX = moveInput.x * speed;
        anim.SetFloat("mOVE", moveInput.x);

        isGrounded = Physics2D.OverlapCircle(groundcheck.position, groundRadius, groundLayer);


        if (jump.action.WasPressedThisFrame() && isGrounded)
        {
            rb.AddForce(Vector2.up * JSpeed, ForceMode2D.Impulse);
            anim.SetTrigger("Jump");

        }
        if (shoot.action.WasPressedThisFrame() && isGrounded)
        {
            Instantiate(bullet, bulletPosition.position, bulletPosition.rotation);
        }

        {
            if (moveInput.x > 0f)
                transform.localScale = new Vector3(1f, 1f, 1f);
            else if (moveInput.x < 0f)
                transform.localScale = new Vector3(-1f, 1f, 1f);


        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(groundcheck.position, groundRadius);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        life -= 1;
        if (life ==0)
        {
            isDead = true;
            Destroy(gameObject);
            Debug.Log("isDead");
        }
        if(collision.CompareTag("Cube"))
        {
            life -= 1;
            Debug.Log("La vida del jugador es" + life);
            if (life == 0)
            {
                Destroy(gameObject);
            }
        }
      if (collision.CompareTag("Circle"))
        {
           Destroy(collision.gameObject);
           Debug.Log("Circle");
            
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("Saliendo");
    }
}

