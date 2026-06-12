using UnityEngine;
using TMPro;
public class TimmerBehaviour : MonoBehaviour {
    private float timer = 0.0f;
    private TextMeshProUGUI m_text;
   
         
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
       
        m_text = GetComponent<TextMeshProUGUI>();
        Component [] cmps = GetComponents<Component>();

        if (m_text == null) {
            Debug.Log("no TextMeshProUGUI found.");
        }
    
        timer = Time.time;
       // Debug.Log("time thus far; " + timer);
    }

    // Update is called once per frame
    void Update() {
        timer = Time.time;

        if (m_text != null) {
            int minutes = Mathf.FloorToInt(timer / 60);
            int seconds = Mathf.FloorToInt(timer % 60);
            string timeLabel =
            string.Format("Time:  {0:00}:{1:00}", minutes, seconds);
            m_text.SetText(timeLabel);
        }
    }
}
