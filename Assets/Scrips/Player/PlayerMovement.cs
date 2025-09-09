using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Timeline;
using TMPro;


         
public class PlayerMovement : MonoBehaviour
{
    // A força para o pulo. Pode ser ajustada no Inspector.

    [SerializeField] private float jumpForce = 5f;

    private Animator anim;

    private bool isJumping = false;

    // A velocidade de movimento horizontal. Ajustável no Inspector.
    [SerializeField] private float speed = 5f;

    // A direção do movimento horizontal (recebe o valor do input).
    private float direcao;

    // A referência para o componente Rigidbody2D.
    private Rigidbody2D rb;

    public int life;

    public TextMeshProUGUI textLife;


    // Start é chamado antes do primeiro frame de atualização.
    void Start()
    {
        // Pega o componente Rigidbody2D no mesmo GameObject.
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        isJumping = false;
    }

    // Update é chamado uma vez por frame.
    void Update()
    {
        textLife.text = life.ToString();

        // Obtém o input horizontal (teclas A/D ou setas).
        Attack();

        direcao = Input.GetAxisRaw("Horizontal");

        // Aplica a velocidade horizontal.
        if (direcao > 0 || direcao < 0)
        {
            anim.SetBool("IsRun", true);
        }
        else
        {
            anim.SetBool("IsRun", false);
        }


        rb.linearVelocity = new Vector2(direcao * speed, rb.linearVelocity.y);

        // Verifica se o botão "Jump" foi pressionado e se o personagem não está pulando.
        if (Input.GetButtonDown("Jump") && !isJumping)
        {
            // Aplica uma força vertical para fazer o personagem pular.
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            isJumping = true;
            anim.SetBool("IsJump", true);
        }

        // Vira o personagem horizontalmente com base na direção do movimento.
        if (direcao > 0)
        {
            transform.localScale = new Vector2(0.75f, 0.75f);
        }
        else if (direcao < 0)
        {
            transform.localScale = new Vector2(-0.75f, 0.75f);
        }
    }
    void Attack()
    {
        if (Input.GetButtonDown("Fire1"))
            anim.Play("Attack", -1);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("chao"))
        {
            isJumping = false;
            anim.SetBool("IsJump", false);


        }
    }

}
