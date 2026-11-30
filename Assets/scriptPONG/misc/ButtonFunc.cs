using System;
using Unity.Mathematics;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonFunc : MonoBehaviour
{
    public  GameObject enemy;
    public GameObject player;
    Variaveis var;
    SpawnerBall c;

    void Start()
    {
        var = FindAnyObjectByType<Variaveis>();
        GameObject sapwner = GameObject.FindGameObjectWithTag("spawner");
        c = sapwner.GetComponent<SpawnerBall>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void multplayer()
    {
        Instantiate(enemy, new Vector3(8,0,0),quaternion.identity);
        Instantiate(player, new Vector3(-8,0,0),quaternion.identity);
        c.comecou = true;

        var = FindAnyObjectByType<Variaveis>();
        var.speed_ += 2;
        gamemanager.Instance.multplayer = true;
        gamemanager.Instance.JOGAR.SetActive(false);
    }
    public void singleplayer()
    {
        c.comecou = true;
        gamemanager.Instance.multplayer = false;
        gamemanager.Instance.JOGAR.SetActive(false);
        gamemanager.Instance.dificuldade.SetActive(true);
    }
    public void Try_Again()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void f()
    {
        
        Instantiate(enemy, new Vector3(8,0,0),quaternion.identity);
        Instantiate(player, new Vector3(-8,0,0),quaternion.identity);
        c.comecou = true;
        gamemanager.Instance.dificuldade.SetActive(false);
    }
    public void d()
    {
        //cria os jogadores 
        Instantiate(enemy, new Vector3(8,0,0),quaternion.identity);
        Instantiate(player, new Vector3(-8,0,0),quaternion.identity);
       
        var = FindAnyObjectByType<Variaveis>();
        c.comecou = true;
        var.speed_ += 2;
        gamemanager.Instance.dificuldade.SetActive(false);
        
    }
    public void impossivel()
    {
        Instantiate(enemy, new Vector3(8,0,0),quaternion.identity);
        Instantiate(player, new Vector3(-8,0,0),quaternion.identity);
        
        var = FindAnyObjectByType<Variaveis>();
        c.comecou = true;
        var.speed_ *= 2;
        gamemanager.Instance.dificuldade.SetActive(false);
    }
}
