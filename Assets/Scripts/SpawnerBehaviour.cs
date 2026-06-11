using UnityEngine;

public class SpawnerBehaviourScript : MonoBehaviour{
    public GameObject platformPrefab;
    public float min = 0.88f; //0.70-2
    public float max = 6.0f; //7.5-10.32
    public float minPos = -8.61f; //0.70-2
    public float maxPos = 8.61f; //7.5-10.32
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
    
     Vector3 spawnerpos1 = transform.position;
        spawnerpos1.y = spawnerpos1.y - 2.0f;
        GameObject newPlatform1 = Instantiate(platformPrefab, spawnerpos1, Quaternion.identity);
     Vector3 spawnerpos2 = transform.position;
        spawnerpos2.y = spawnerpos2.y - 4.0f;
        GameObject newPlatform2 = Instantiate(platformPrefab, spawnerpos2, Quaternion.identity);
        float randomLength = Random.Range(min, max);
//assign the randomLength to the newly created object
    Vector3 scale = transform.localScale;
    scale.x = randomLength;
    newPlatform1.transform.localScale = scale;
    // place it at a random position
    float randomPosition = Random.Range(minPos, maxPos);
    Vector3 newPosition = newPlatform1.transform.position;
    newPosition.x = randomPosition;
    newPlatform1.transform.position = newPosition;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
