using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class Plantinha : MonoBehaviour
{
     public float tempoMaximo = 180f; // Tempo inicial em segundos (2 minutos)
    private float tempoAtual;
    private bool timerAtivo = true;
 
    public TMP_Text textoTimer;
     void Start()
    {
        tempoAtual = tempoMaximo;
    }


   //  public TMP_Text textoFinal;
        //bool flores=false,flores2=false;
       // public Animator animRegador;
    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.tag=="Player")
        SceneManager.LoadScene("PresenteCutscene02");
        PararTimer();
    }

    void Update()
    {
        /*
        if (timerAtivo)
        {
            tempoAtual -= Time.deltaTime; // Contagem regressiva
 
            // Atualiza o texto do Timer no UI
            textoTimer.text = "Tempo: " + Mathf.CeilToInt(tempoAtual) + "s";
 
            // Se o tempo acabar, o jogador perde
            if (tempoAtual <= 0)
            {
                PerderJogo();
            }
        }*/
    }

    
    public void PararTimer()
    {
        textoTimer.text = "";
        timerAtivo = false; // Para o timer
    }

     void PerderJogo()
    {
        Debug.Log("Tempo esgotado! Você perdeu!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reinicia a cena
    }


}