using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    private float score;
    public TextMeshProUGUI finalScoreText;
    public bool gameOver=false;
    public bool gameStarted=false;


    void Awake(){
        instance=this;
    }

    void Start()
    {
        Time.timeScale=1;
        gameOver=false;
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(!gameStarted || gameOver){
            return;
        }

        if(gameStarted){
            score+=Time.deltaTime*1f;
            scoreText.text="Score: "+Mathf.FloorToInt(score);
            Debug.Log("score: "+score);
        }

        
    }

    public void EndGame(){
        Debug.Log("ENDGAME");
        gameOver=true;
        Time.timeScale=0;
        gameOverPanel.SetActive(true);
        int finalScore=Mathf.FloorToInt(score);
        Debug.Log("Final Score: "+finalScore);
        finalScoreText.text="Score: "+Mathf.FloorToInt(score);
    }

    public void ReplayGame(){
        Time.timeScale=1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
