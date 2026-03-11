using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnDel : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("SpawnCheck"))
        {
            Destroy(collision.transform.parent.parent.gameObject);
        }
    }
}
