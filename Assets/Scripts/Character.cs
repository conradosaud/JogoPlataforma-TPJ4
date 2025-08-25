using UnityEngine;
using UnityEngine.Rendering;

public class Character : MonoBehaviour
{

    public float velocidade = 5;
    public float velocidadeMaxima = 5;
    public float forcaPulo = 5;
    public float distanciaRaycast = 1;
    public Transform checarChao;

    bool podePular = true;

    Rigidbody2D rigidbody;

    void Start()
    {
        rigidbody = transform.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        horizontal = horizontal * velocidade * Time.deltaTime;

        bool pulo = Input.GetButtonDown("Jump"); // Invés do GetAxis comum
        
        // Lógica com Raycast
        podePular = Physics2D.Raycast(transform.position, Vector2.down, distanciaRaycast, LayerMask.GetMask("Ground"));

        // Lógica com sobreposição
        //podePular = Physics2D.OverlapBox(checarChao.position, checarChao.GetComponent<BoxCollider2D>().bounds.size, 0, LayerMask.GetMask("Ground"));

        rigidbody.linearVelocityX += horizontal;
        rigidbody.linearVelocityX = Mathf.Clamp(rigidbody.linearVelocityX, -velocidadeMaxima, velocidadeMaxima);
        
        // Parar imediatamente
        if (horizontal == 0) 
            rigidbody.linearVelocityX = 0;

        if (pulo == true && podePular == true)
        {
            rigidbody.AddForce(new Vector2(0, forcaPulo), ForceMode2D.Impulse);
            podePular = false;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(checarChao.position, checarChao.GetComponent<BoxCollider2D>().bounds.size);
    }

}
