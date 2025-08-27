using UnityEngine;

public class Projetil : MonoBehaviour
{

    public Vector3 direcao;
    public float velocidade = 20;

    private void Start()
    {
        Destroy(transform.gameObject, 5);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += direcao * velocidade * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("Chao"))
        {
            Destroy(collision.gameObject);
        }
        Destroy(transform.gameObject); 
    }

}
