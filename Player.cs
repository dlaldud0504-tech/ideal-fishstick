using System;
using System.Collections;
using System.Data;
using UnityEngine;

public class Player : MonoBehaviour
{
    static public Player instance;
    Rigidbody2D rb;
    [SerializeField]
    float force;
    int hp;
    public int Hp
    {
        get
        {
            return hp;
        }
        set
        {
            if (value <= 0)
            {
                GameManager.instance.GameOver();
                return;
            }
                
            if (value < hp)
                Hit();
            else if (value > hp)
                Heal();
            hp = value;
        }
    }
    private void Awake()
    {
        instance = this;
    }

    const int MAXJUMPCOUNT = 2;
    int jumpCount;
    void Start()
    {
        hp = 99;
        rb = GetComponent<Rigidbody2D>();
        jumpCount = MAXJUMPCOUNT;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && jumpCount >0 )
        {
            rb.velocity = Vector2.zero;
            rb.AddForce(Vector3.up * force, ForceMode2D.Impulse);
            jumpCount--;
        }
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("floor"))
        {
            jumpCount = MAXJUMPCOUNT;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("coin"))
        {
            Destroy(collision.gameObject);
            GameManager.instance.Point++;
        }
    }

    void Hit()
    {
        StartCoroutine(HitEffect());
        StartCoroutine(HitMove());
    }
    void Heal()
    {
        StartCoroutine(HealEffect());
        StartCoroutine(HealMove());
    }

    IEnumerator HitEffect()
    {
        for (int i = 0; i < 3; i++)
        {
            transform.GetComponent<SpriteRenderer>().color = Color.red;
            yield return new WaitForSeconds(0.1f);
            transform.GetComponent<SpriteRenderer>().color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }
    }
    IEnumerator HitMove()
    {
        float moveScale = 0;
        Vector2 vec = transform.position;
        while (moveScale < 2.5)
        {
            vec.x -= 0.1f;
            transform.position = vec;
            moveScale += 0.1f;
            yield return new WaitForSeconds(0.02f);
        }
    }
    IEnumerator HealEffect()
    {
        for (int i = 0; i < 3; i++)
        {
            transform.GetComponent<SpriteRenderer>().color = Color.green;
            yield return new WaitForSeconds(0.1f);
            transform.GetComponent<SpriteRenderer>().color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }
    }
    IEnumerator HealMove()
    {
        if (transform.position.x >= -1)
            yield break;
        float moveScale = 0;
        Vector2 vec = transform.position;
        while (moveScale < 2.5)
        {
            vec.x += 0.1f;
            transform.position = vec;
            moveScale += 0.1f;
            yield return new WaitForSeconds(0.02f);
        }
    }
}
