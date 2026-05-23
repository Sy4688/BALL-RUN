using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed=15f;
    // Update is called once per frame
    void Update()
    {
        if(GameManager.instance.gameOver){
            return;
        }

        transform.Translate(Vector3.down*speed*Time.deltaTime);

        if(transform.position.y<-4.5f){
            Destroy(gameObject);
        }
        
    }
}
