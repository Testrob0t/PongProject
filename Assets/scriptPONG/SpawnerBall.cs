using UnityEngine;

public class SpawnerBall : MonoBehaviour
{
    public GameObject BALL;
    public bool spawnou = false;
    public bool comecou = false;

    void Start()
    {
        
    }
    void Update()
    {
        if(comecou == true)
        {
        if(gamemanager.Instance.pause == true)
        {
            this.enabled = false;
        }
        else
        {
            if (spawnou == false)
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                Instantiate(BALL,new Vector3(0,Random.Range(-4,3),0),Quaternion.identity);
                spawnou = true;
                }
            }  
        }
        }
    }
}
