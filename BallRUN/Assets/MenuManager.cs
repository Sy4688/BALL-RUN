using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject menuPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     Time.timeScale=0;   
    }

    public void startGame(){
        gameObject.SetActive(false);
        Debug.Log("START CLICKED");
        //menuPanel.SetActive(false);
        Debug.Log(menuPanel.activeSelf);
        Time.timeScale=1;
        GameManager.instance.gameStarted=true;
    }
}
