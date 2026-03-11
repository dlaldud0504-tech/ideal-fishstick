using UnityEngine;

public class Floor : MonoBehaviour
{
    private void Update()
    {
        transform.Translate(Vector3.left * GameManager.instance.speed * Time.deltaTime);
    }
}
