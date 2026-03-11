using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Sheri : MonoBehaviour
{
    [SerializeField]
    float moveScale;
    [SerializeField]
    float moveSpeed;
    Vector2 vec;
    float t;
    private void Start()
    {
        vec = transform.position;
    }
    private void Update()
    {
        t += Time.deltaTime;
        vec.y += Mathf.Sin(t* moveSpeed) * moveScale*-1;
        if(GameManager.instance.turn>2)
            vec.x += Mathf.Cos(t* moveSpeed) * moveScale * -1;
        if (GameManager.instance.turn > 3)
            transform.Rotate(new Vector3(0, 0, 3));
        transform.position = vec;

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision?.GetComponent<Player>())
        {
            Player.instance.Hp = 0;
            GameManager.instance.gameOverText.text = "∫Ÿ¿‚«˚¥Ÿ!";
        }
    }
}
