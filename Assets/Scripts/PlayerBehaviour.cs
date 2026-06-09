using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerBehavior : MonoBehaviour {
    public float moveSpeed = .1f;
    public float jumpForce;
    public bool moving;
    public bool jumping;
    void Start() {
        moving =false;
        jumping = false;
    }

    // Update is called once per frame
    void Update() {
        float currentSpeed = moveSpeed;
    if (Keyboard.current.leftArrowKey.isPressed ||
        Keyboard.current.aKey.isPressed ||
        Keyboard.current.rightArrowKey.isPressed ||
        Keyboard.current.dKey.isPressed) {
        }else{
        moving = false; //player not moving
        }
    
    if (Keyboard.current.leftArrowKey.isPressed || 
        Keyboard.current.aKey.isPressed) {
            currentSpeed = moveSpeed;
        }
    if (moving) {
        Vector2 current =transform.position;
        current.x = current.x + currentSpeed;
        transform.position = current;
    }
    if (Keyboard.current.upArrowKey.wasPressedThisFrame && jumping == false){
        jumping = true;
        // add the code here for jumping
        Rigidbody2D body = GetComponent <Rigidbody2D>();
        body.AddForceY(jumpForce, ForceMode2D.Impulse);
    }

    if(Keyboard.current.leftArrowKey.isPressed || 
       Keyboard.current.aKey.isPressed){
        Vector2 current = transform.position;
        current.x = current.x - moveSpeed;
        transform.position = current;
       }
    if(Keyboard.current.rightArrowKey.isPressed || 
       Keyboard.current.dKey.isPressed){
        Vector2 current = transform.position;
        current.x = current.x + moveSpeed;
        transform.position = current;
       }
        
    }
      
      
      
      
      
      
public void OnCollisionEnter2D(Collision2D other) {
            jumping = false;
        }
}