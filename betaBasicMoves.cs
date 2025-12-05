using UnityEngine;

public class Player : MonoBehaviour
{
    
     public Rigidbody2D rb;
    [SerializeField]private float moveSpeed = 3.5f;
    [SerializeField] private float xInput;
    [SerializeField] private float jumpForce = 4.5f;
    private Animator anim;
    bool facingRight = true;
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private bool isGrounded;
    [SerializeField] private LayerMask whatIsGround;
    /*Basicamente, tudo que você pensa que não da pra fazer na programação dá pra resolver com váriaveis
     No caso de facingRight, criamos uma variável do tipoBool, e atríbuimos a ela valores de verdadeiro e falso, sendo verdade */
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
        GroundCheck();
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
        if (isGrounded) {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        } //altera o valor do eixo y, fazendo o objeto pular;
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

    private void OnDrawGizmos()//desenha uma linha entre a posição do player e o chão, pode ser ajustado e é ilustrativo.

    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));   
    }

    private void GroundCheck()// atribui ao bool isGrounded a colisão entre o player e o chão, determinado por um raio que vai da posição do player até o chão
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
        //.Raycast: cria uma espécie de linha, raio, tem função dentro da engine diferente de Gizmos.DrawLine
        //transform.position: posição atual do player
        //Vector2.down: direção do raio
        //groundCheckDistance: distância do raio
        //whatIsGround: determina o layerMask que o raio toca

        //layerMask é como uma máscara que se atribui a diferentes tipos de objetos e que pode ser usado para detectar colisões e assim decidir diferentes comportamentos.
        //por exemplo, pode se atribuir um layerMask de lava, e assim relacionar a ele um código em que um player tome dano ao tocar nessa máscara.
    }



}


