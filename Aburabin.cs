using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Aburabin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>())
        {
            Player.instance.Hp--;
            Destroy(gameObject);
        }
    }
}
