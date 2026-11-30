using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BallBehaviour : MonoBehaviour
{
     public  float velx;
     public float vely;
    Variaveis var;
    SpawnerBall spawn;
    Rigidbody2D rb;
    
    void Start()
    {
        var =gameObject.GetComponent<Variaveis>();
        spawn  = FindAnyObjectByType<SpawnerBall>();
        rb = gameObject.GetComponent<Rigidbody2D>();
       
        velx = Random.Range(4f,6f);
        vely = Random.Range(1f,5f);
        rb.linearVelocity = new Vector3(velx , vely , 0);
    }

    // Update is called once per frame
    void Update()
    {
        if(gamemanager.Instance.pause == true)
        {
            this.enabled = false;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "GOL" || collision.gameObject.tag == "GOLEnemy")
        {
            Destroy(this.gameObject);
            spawn.spawnou = false;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
//colisão cm o player;
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "Enemy")
        {
            velx *= -1;
            if (velx > 0)
            {
                velx += var.speed_ * 0.2f; 
            }
            else
            {
                velx -= var.speed_ * 0.2f; 
            }
            if (vely > 0)
            {
                vely += var.speed_* 0.2f;
            }
            else
            {
                vely -= var.speed_ * 0.2f;
            }
            rb.linearVelocity = new Vector3(velx, vely, 0);
        }
        //colisão com a parede;
            if(collision.gameObject.tag == "WALL")
            {
                vely *= -1;    
            }
            rb.linearVelocity = new Vector3(velx, vely, 0);
    }
}

