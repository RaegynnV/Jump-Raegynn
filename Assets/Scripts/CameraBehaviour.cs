using UnityEngine;

public class CameraBehaviour : MonoBehaviour{
    public float offset;
    public GameObject spawner;
    public GameObject despawner;
    public GameObject LeftWall;
    public GameObject RightWall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        
    }

    // Update is called once per frame
    void Update() {
        
    }

public void OnTriggerEnter2D(Collider2D other) {
    //something touches the trigger collider
    if(other.gameObject.CompareTag("Player")){
        moveUp(gameObject);
        moveUp(spawner);
        moveUp(despawner);
        moveUp(LeftWall);
        moveUp(RightWall);
        spawner.GetComponent<SpawnerBehaviour>().createPlatform();

    }
}
public void moveUp(GameObject objectToMove) {
        Vector3 currentPos = objectToMove.transform.position;
        currentPos.y = currentPos.y + offset;
        objectToMove.transform.position = currentPos;
    }


}
