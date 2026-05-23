using UnityEngine;

public class RoadLineMovement : MonoBehaviour
{
    public float speed=1.0f;

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale==0){
            return;
        }

        transform.Translate(Vector3.down*speed*Time.deltaTime);

        if(transform.position.y<=-7f){
            transform.position=new Vector3(transform.position.x, 7f, transform.position.z);
        }
        
    }
}
