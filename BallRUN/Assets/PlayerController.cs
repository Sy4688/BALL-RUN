using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float laneOffset = 4f;

    private int currentLane=1;

    private bool gameOver=false;

    // Update is called once per frame
    void Update()
    {
        if(gameOver){
            return;
        }

        if(Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)){
            ChangeLane(-1);
        }
        if(Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)){
            ChangeLane(1);
        }
        MoveToLane();
    }

    void ChangeLane(int direction){
        currentLane+=direction;
        currentLane=Mathf.Clamp(currentLane,0,2);
    }

    void MoveToLane(){
        float[] lanePositions={-4f,0,4f};
        
        transform.position=new Vector3(lanePositions[currentLane], transform.position.y,0);
    }

    private void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Obstacle")){
            Debug.Log("Game Over!");
            gameOver=true;
            GameManager.instance.EndGame();
        }
    }
}
