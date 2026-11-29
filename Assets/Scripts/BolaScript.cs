using System.Collections.Generic;
using UnityEngine;

public class BolaScript : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float aderencia;
    [SerializeField] private float aceleracao;
    [SerializeField] private float velocidadeMaxima;
    [SerializeField] private float distanciaChao;
    private int direction = 1;
    public int Direction
    {
        get { return direction; }
        set { if (value == 1 || value == -1) direction = value; }
    }
    private int chao;
    private Vector2 lastNormal = Vector2.down;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        chao = LayerMask.GetMask("Chao");
    }

    void FixedUpdate()
    {
        if (rb.IsTouchingLayers(chao))
        {
            List<ContactPoint2D> contacts = new List<ContactPoint2D>();
            int count = rb.GetContacts(contacts);
            if (count > 0)
            {
                float point = contacts[0].point.x;
                int idx = 0;
                for(int i = 1; i < count; i++)
                {
                    if (direction == 1 && contacts[i].point.x < point || direction == -1 && contacts[i].point.x > point)
                    {
                        point = contacts[i].point.x;
                        idx = i;
                    }
                }
                if (contacts[idx].normal.y > 0)
                {
                    rb.AddForce(Vector2.Perpendicular(contacts[idx].normal * direction) * aceleracao);
                    lastNormal = -contacts[idx].normal;
                }
            }
        }
        else
        {
            if(lastNormal != Vector2.zero)
            {
                RaycastHit2D hit = Physics2D.Raycast(transform.position, lastNormal, distanciaChao, chao);
                if (hit)
                {
                    rb.AddForce(-hit.normal * rb.linearVelocity.magnitude * aderencia);
                }
            }
            lastNormal = Vector2.zero;
        }
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, velocidadeMaxima);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Direita"))
        {
            direction = -1;
        }
        else if (collision.CompareTag("Esquerda"))
        {
            direction = 1;
        }
        else if (collision.CompareTag("Finish"))
        {
            FindAnyObjectByType<UIScript>().LevelPassed(true);
        }
    }
}
