//using UnityEngine;

//public class ColumnsS : MonoBehaviour
//{
//    private GameObject[] columns;
//    public GameObject columnPre;
//    private Vector2 objPosistion = new Vector2(-15f, -25f);
//    public int columnPoolSize = 5;
//    private float timeLastSpawn;
//    public float spwanRate = 4f;
//    public float columnMin = -2f;
//    public float columnMax = 2f;
//    public float spawnXPosition = 10f;
//    private int curr = 0;
//    void Start()
//    {
//        columns = new GameObject[columnPoolSize];
//        for (int i = 0; i < columnPoolSize; i++) 
//        {
//            columns[i]=(GameObject)Instantiate(columnPre,objPosistion,Quaternion.identity);
//        }
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        timeLastSpawn += Time.deltaTime;
//        if (GameController.instance.gameOver == false && timeLastSpawn >= spwanRate)
//        {
//            timeLastSpawn = 0;
//            float spawnYPosition=Random.Range(columnMin,columnMax);
//            columns[curr].transform.position=new Vector2(spawnXPosition,spawnYPosition);
//            curr++;
//            if(curr>=columnPoolSize)
//                curr = 0;
//        }
//    }
//}
using UnityEngine;

public class ColumnsS : MonoBehaviour
{
    private GameObject[] columns;
    public GameObject columnPre;
    private Vector2 objPosistion = new Vector2(-15f, -25f);
    public int columnPoolSize = 5;
    private float timeLastSpawn;
    public float minSpawnRate = 2.5f; 
    public float maxSpawnRate = 5f;  
    private float targetSpawnTime; 
    public float columnMin = -2f;
    public float columnMax = 2f;
    public float spawnXPosition = 10f; 
    private int curr = 0;

    void Start()
    {
        columns = new GameObject[columnPoolSize];
        for (int i = 0; i < columnPoolSize; i++)
        {
            columns[i] = (GameObject)Instantiate(columnPre, objPosistion, Quaternion.identity);
        }
        targetSpawnTime = Random.Range(minSpawnRate, maxSpawnRate);
    }

    void Update()
    {
        timeLastSpawn += Time.deltaTime;
        if (GameController.instance.gameOver == false && timeLastSpawn >= targetSpawnTime)
        {
            timeLastSpawn = 0; 

            float spawnYPosition = Random.Range(columnMin, columnMax);
            columns[curr].transform.position = new Vector2(spawnXPosition, spawnYPosition);
            curr++;
            if (curr >= columnPoolSize)
                curr = 0;
            targetSpawnTime = Random.Range(minSpawnRate, maxSpawnRate);
        }
    }
}