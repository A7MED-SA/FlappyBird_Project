using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    public GameObject gameoverText;
    public GameObject resetText;
    public TextMeshProUGUI scoreTitle; 
    public bool gameOver=false;
    public float scrollSpeed = -1.5f;
    private int score = 0;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this) 
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver && Input.GetMouseButtonDown(0)) 
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    public void birdDead()
    {
        gameoverText.SetActive(true);
        resetText.SetActive(true);
        gameOver=true;
    }
    public void birdScore()
    {
        if (gameOver)
            return;
        score++;
        scoreTitle.text = "Score : "+score.ToString();

    }
}
