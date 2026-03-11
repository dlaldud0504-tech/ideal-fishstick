using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartStory : MonoBehaviour
{
    [SerializeField]
    List<GameObject> storys;
    [SerializeField]
    AudioClip startBgm;
    [SerializeField]
    AudioClip storyBgm;
    AudioSource bgm;
    int index = 1;
    private void Start()
    {
        bgm = GetComponent<AudioSource>();
        bgm.clip = startBgm;
        bgm.Play();
    }
    public void StoryStart()
    {
        bgm.clip = storyBgm;
        bgm.Play();
        StartCoroutine(StoryRead());
    }
    IEnumerator StoryRead()
    {
        while (true)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                if (index == storys.Count)
                    SceneManager.LoadScene("SampleScene");
                storys[index - 1].SetActive(false);
                storys[index].SetActive(true);
                index++;
            }
            yield return null;
        }
        
    }
}
