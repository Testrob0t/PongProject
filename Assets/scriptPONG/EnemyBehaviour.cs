using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyBehaviour : MonoBehaviour
{
    Rigidbody2D rb;
    Variaveis var;
    GameObject ball;
    
    void Start()
    { 
        rb = gameObject.GetComponent<Rigidbody2D>();
        var = gameObject.GetComponent<Variaveis>();
    }
    void Update()
    {
        if (gamemanager.Instance.pause == false)
        {  
       if(gamemanager.Instance.multplayer == false)
        {    
            if (ball == null)
            {
                ball = GameObject.FindGameObjectWithTag("Bola");
                return;
            }
            followBall();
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
    void followBall()
    {
        float ylimite = Mathf.Clamp(ball.transform.position.y, -4.32f, 3);
        Vector2 alvo = new Vector2(transform.position.x, ylimite);
        
        transform.position = Vector2.MoveTowards(transform.position, alvo, var.speed_ * Time.deltaTime);
    }
    void multiplayer()
    {
          if (Input.GetKey(KeyCode.UpArrow))
        {
            rb.linearVelocity = new Vector2(0 , var.speed_);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            rb.linearVelocity = new Vector2(0 , -var.speed_);
        }
        else
        {
            rb.linearVelocity = new Vector2(0,0);
        }
           
    }
}
