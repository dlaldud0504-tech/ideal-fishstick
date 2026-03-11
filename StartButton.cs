using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartButton : MonoBehaviour
{
    [SerializeField]
    GameObject startImage;
    [SerializeField]
    GameObject storyImage;
    [SerializeField]
    StartStory story;
    public void OnStatButton()
    {
        story.StoryStart();
        startImage.SetActive(false);
        storyImage.SetActive(true);
    }
}
