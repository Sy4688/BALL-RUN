using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    private float spawnInterval=1.5f;

    private float timer;

    private float[] lanes= new float[] {-4f,0f,4f};

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer>=spawnInterval){
            Debug.Log("SPAWNING");
            SpawnObstacle();
            timer=0;
        }
    }

    void SpawnObstacle(){
        int obstacleCount=Random.Range(1,3);
        bool[] usedLanes=new bool[3];
        for(int i=0;i<obstacleCount;i++){
            int lane;
            do{
                lane=Random.Range(0,3);
            }
            while(usedLanes[lane]);
            usedLanes[lane]=true;

            Vector3 spawnPos=new Vector3(lanes[lane],6f,0);
        
            Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
        }    
    }
}