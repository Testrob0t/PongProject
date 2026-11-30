using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.Collections;
using UnityEditor.Analytics;
using UnityEngine;
using UnityEngine.UI;

public class gamemanager : MonoBehaviour
{
    public static gamemanager Instance;
    public bool multplayer = false;
    public GameObject JOGAR;
    public TMP_Text ganhador;
    public bool pause = false;
    ContadorEnemy contE;
    ContadorPlayer contP;
    public GameObject resultado;
    public GameObject dificuldade;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        contE = FindAnyObjectByType<ContadorEnemy>();
        contP = FindAnyObjectByType<ContadorPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (contE.Epontos == 10 || contP.Ppontos == 10)
        {
            pause = true;
            if ( contP.Ppontos > contE.Epontos)
            {
                ganhador.text = "Player 2 ganhou";
            }
            else
            {
                ganhador.text = "Player 1 ganhou";
            }
            resultado.SetActive(true);
        }
        else
        {
            pause = false;
        }
    }
}
