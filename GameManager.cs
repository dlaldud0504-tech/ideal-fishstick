using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    static public GameManager instance;
    AudioSource bgm;
    public int turn;
    float t;
    public float speed;
    [SerializeField]
    TextMeshProUGUI pointText;
    
    public TextMeshProUGUI gameOverText;
    [SerializeField]
    Transform spawnPoint;
    [SerializeField]
    GameObject gameOver;
    float point;
    public float Point
    {
        get { return point; }
        set
        { 
            point = value;
            pointText.text = "∏∂≥‡»≠:" + point;
        }
    }
    [SerializeField]
    List<GameObject> floors;
    [SerializeField]
    List<GameObject> background;
    private void Awake()
    {
        Time.timeScale = 1f;
        bgm = GetComponent<AudioSource>();
        instance = this;
        speed = 5;
        bgm.Play();
    }
    private void Update()
    {
        t += Time.deltaTime;
        if (t > 60&& t < 120)
        {
            speed = 7;
            turn = 1;
            StartCoroutine(FaidOut());
        }
        else if (t > 120 && t < 180)
        {
            speed = 9;
            turn = 2;
            StartCoroutine(FaidOut());
        }
        else if (t > 180 && t < 240)
        {
            speed = 11;
            turn = 3;
            StartCoroutine(FaidOut());
        }
        else if (t > 240)
        {
            speed = 13;
            turn = 4;
            StartCoroutine(FaidOut());
        }

        if (Point > 2000)
        {
            Clear();
        }
    }
    public void Spawn()
    {
        Floor floor = Instantiate(floors[Random.Range(0, floors.Count)]).GetComponent<Floor>();
        floor.transform.position = spawnPoint.position;
    }
    IEnumerator FaidOut()
    {
        float t = 0;
        float color = 1;
        while (t < 5)
        {
            t += Time.deltaTime;
            background[turn-1].GetComponent<SpriteRenderer>().
                color = new Color(color, color, color); 
            color -= t/5;
            yield return null;
        }
        background[turn - 1].SetActive(false);
        StartCoroutine(FaidIn());
    }
    IEnumerator FaidIn()
    {
        background[turn].SetActive(true);
        float t = 0;
        float color = 0;
        while (t < 5)
        {
            t += Time.deltaTime;
            background[turn].GetComponent<SpriteRenderer>().
                color = new Color(color, color, color);
            color += t / 5;
            yield return null;
        }
        
    }
    public void GameOver()
    {
        bgm.Stop();
        gameOver.SetActive(true);
        Time.timeScale = 0f;
    }    
    public void Clear()
    {
        SceneManager.LoadScene("Clear");
    }    
}
