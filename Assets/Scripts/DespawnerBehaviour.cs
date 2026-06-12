using UnityEngine;

public class DespawnerBehaviour : MonoBehaviour{
    public GameObject gameOverPanal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        
    }

    // Update is called once per frame
    void Update() {
        
    }
    public void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag("Platform")) {
            Destroy(other.gameObject);
        }
        
        if(other.gameObject.CompareTag("Player")) {
            gameOverPanal.SetActive(true);
        }
      }
 }
