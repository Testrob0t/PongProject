using UnityEngine;
using UnityEngine.UI;

public class ContadorPlayer : MonoBehaviour
{
    public Text player;
    public int Ppontos;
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
            Ppontos += 1; 
            player.text = Ppontos.ToString();
        }
    }
}
