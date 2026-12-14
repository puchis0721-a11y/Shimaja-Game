using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Controller : MonoBehaviour
{
    public float Speed = 5f;
    
    private Vector2 movement;
    
    public float jumpPower;
    
    public Rigidbody2D RB;

	public bool isjumping;
    
    void Start()
    {
        
    }

    
    void Update()
    {
        Vector2 vel = new Vector2(0, RB.linearVelocityY);
        
        if (Input.GetKey(KeyCode.RightArrow))
        {
            vel.x = Speed;
        }
        
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            vel.x = -Speed;
        }
        
        if (Input.GetKeyDown(KeyCode.Z) && !isjumping)
        {
            vel.y = jumpPower; 
			isjumping = true;
            
        }
        
        if (transform.position.y < -20)
        {
            PlayerPrefs.SetString("LastLevel", SceneManager.GetActiveScene().name);
            
            PlayerPrefs.Save();
            FindAnyObjectByType<song>().StopMusic();
            SceneManager.LoadScene("Game Over");
        }
        
        RB.linearVelocity = vel;
        
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Untagged"))
        {
            isjumping = false;
        }
    }
   
    
}