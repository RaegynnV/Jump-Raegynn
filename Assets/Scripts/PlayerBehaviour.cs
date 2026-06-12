using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerBehavior : MonoBehaviour {
   
    public float moveSpeed = .1f;
    public float jumpForce;
    public bool moving;
    public bool jumping;
     private Rigidbody2D body;
     private AudioSource jumpsound;
     Animator anim ;
     private int altitude;
     public TMP_Text altitudeText;
    void Start() {
        moving =false;
        jumping = false;
        body = GetComponent <Rigidbody2D>();
        anim = GetComponent<Animator>();
        jumpsound = GetComponent<AudioSource>();
        altitude = 0;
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
        jumpsound.Stop();
        jumpsound.Play();
        altitude = (int) transform.position.y * 10;
        altitudeText.text = "Altitude: " + altitude.ToString();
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