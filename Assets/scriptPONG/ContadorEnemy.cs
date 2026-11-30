using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ContadorEnemy : MonoBehaviour
{
    public Text enemy;
    public int Epontos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bola")
        {
            Epontos += 1;
            enemy.text = Epontos.ToString();
        }
    }
}
