using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour {
    
  public int number1;  
  private float number2;
  public bool awake = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        print(number1);
    }

    // Update is called once per frame
    void Update(){

        print(number1);
       print("n2: " + number2);
    }
}
