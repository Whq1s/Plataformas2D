using UnityEngine;

public class Enemy : MonoBehaviour
{

    public float vel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        vel = 1;
    }

    // Update is called once per frame
    void Update(){
         transform.Translate(Vector2.right * vel * Time.deltaTime);        
    }

    void OnTriggerEnter2D(Collider2D collision){
        if(collision.transform.tag == "LevelBorder"){
            transform.Rotate(0, 180, 0);
        }
        
    }


}
