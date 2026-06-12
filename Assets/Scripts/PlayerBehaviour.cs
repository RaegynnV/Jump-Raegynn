using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerBehavior : MonoBehaviour {
   
    public float moveSpeed = .1f;
    public float jumpForce;
    public bool moving;
    public bool jumping;
     private Rigidbody2D body;
     Animator anim ;
    void Start() {
        moving =false;
        jumping = false;
        body = GetComponent <Rigidbody2D>();

        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
   
    
    
    
    void Update() {

    if (moving) {
           anim.SetBool("isMoving", true);
        }
        else {
            anim.SetBool("isMoving", false);
        }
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
    if ((Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame
     || Keyboard.current.spaceKey.wasPressedThisFrame) && jumping == false) {
        jumping = true;
        // add the force to the object to jump
        float number = Random.Range(0.1f, 2.0f);
        print(number);
        body.AddForceY(jumpForce+number, ForceMode2D.Impulse);
        
        //int RandomIndex = Random.Range(0, enemies.Length);

        //GameObject current = enemies [RandomIndex];

        //print(RandomIndex + ": " + currentObject.name);
        // Vector2 currentpos = currentObject.transform.position;
        // currentpos.x = currentpos.x + 1;
       // currentObject.transform.position = current;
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
      
         
public void OnCollisionStay2D(Collision2D other) {
         if (body.linearVelocityY <= 0) {
          jumping = false;
         }
      }

 
public void OnCollisionExit2D(Collision2D other) {
            jumping = true;
}
}