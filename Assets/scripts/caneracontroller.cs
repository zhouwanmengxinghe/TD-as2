using UnityEngine;

public class caneracontroller : MonoBehaviour
{

    public float speed = 2; // WASD pan speed
    public float mouseSpeed = 150; 
	
	// Update is called once per frame
	void Update () {
        
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        float mouse = Input.GetAxis("Mouse ScrollWheel");
       
        transform.Translate(new Vector3(-x*speed, mouse*mouseSpeed, -y*speed) *Time.deltaTime ,Space.World);
	}
    
}
