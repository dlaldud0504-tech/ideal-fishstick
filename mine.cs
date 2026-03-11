using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mine : MonoBehaviour
{
    AudioSource Se;
    private void Start()
    {
        Se = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>())
        {
            Se.Play();
            Player.instance.Hp = 0;
            GameManager.instance.gameOverText.text = "지뢰가 터졌다!";
        }
    }
}
