using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;
    Variaveis var;
    public int speed_ = 7;
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        var = gameObject.GetComponent<Variaveis>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gamemanager.Instance.pause == false)
        {   
       if(gamemanager.Instance.multplayer == false)
        {
         move();
        }
        else
        {
            multiplayer();
        }
        }
        else
        {
            this.enabled = false; 
        }
    }
    void move()
    {
        float Vertical = Input.GetAxisRaw("Vertical");
        Vector2 sentido = new Vector2(0,Vertical).normalized;
        rb.linearVelocity = sentido * speed_;
    }
    void multiplayer()
    {
        if (Input.GetKey(KeyCode.W))
        {
            rb.linearVelocity = new Vector2(0 ,  speed_);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            rb.linearVelocity = new Vector2(0 ,  -speed_);
        }
        else
        {
            rb.linearVelocity = new Vector2(0,0);
        }      
    }
}
