using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class NPC: MonoBehaviour
{

    public ControleDialogo controle;
    public GametimeControle gametime;
    public DIalogo dialogo;
 

    void OnTriggerEnter2D (Collider2D col)
    {
        if(col.gameObject.tag  == "Player")
        {
            controle.iniciarDialogo(dialogo);

        }
    }

    private void Update()
    {
        if (controle.finalDiag)
        {
            gametime.timerRunning = true;
        }
    }



}
