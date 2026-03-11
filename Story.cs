using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Story : MonoBehaviour
{
    [SerializeField]
    List<GameObject> storys;
    AudioSource bgm;
    int index = 1;
    private void Start()
    {
        bgm = GetComponent<AudioSource>();
        bgm.Play();
        StartCoroutine(StoryRead());
    }

    IEnumerator StoryRead()
    {
        while (true)
        {
            if (Input.GetKeyDown(KeyCode.Space)|| Input.GetKeyDown(KeyCode.Return))
            {
                if (index == storys.Count)
                    yield break;
                storys[index-1].SetActive(false);
                storys[index].SetActive(true);
                index++;
                if(index == 5)
                    bgm.Stop();
            }
            yield return null;
        }
    }
    
}
