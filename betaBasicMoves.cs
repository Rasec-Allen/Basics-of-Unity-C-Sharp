using UnityEngine;

public class Player : MonoBehaviour
{
    
     public Rigidbody2D rb;
    [SerializeField]private float moveSpeed = 3.5f;
    [SerializeField] private float xInput;
    [SerializeField] private float jumpForce = 4.5f;
    private Animator anim;
    bool facingRight = true;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
       
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
        HandleAnimations();
        HandleFlip();
    }
   
    private void HandleAnimations()
    {
        bool isMoving = rb.linearVelocity.x != 0;

        anim.SetBool("isMoving", isMoving);

    }
    private void HandleMovement()
    {
        xInput = Input.GetAxisRaw("Horizontal");//
        Movement();
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))//se a tecla espaço for apertada o player pula
        {
            Jump();
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); //altera o valor do eixo y, fazendo o objeto pular;
    }

    private void Movement()
    {
        rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);//a velocidade no y se mantém, no solo é 0
    }

    private void HandleFlip()// se a velocidade é >0 ele tá se movendo pra direita, e deve estar olhando para direita.
    {
        if (rb.linearVelocity.x > 0 && facingRight == false)// cuidado com = e ==: // = atribui um valor          // == checa a igualdade (como em matemática)
        {
            Flip();
        } 
        else if (rb.linearVelocity.x<0 && facingRight ==true)
        {
            Flip();
        }
            
    }


    private void Flip()

    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }




}


