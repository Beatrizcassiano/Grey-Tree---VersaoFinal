using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
 
public class Regador : MonoBehaviour


{
     public TMP_Text textoFinal;
        bool flores=false,flores2=false;
        public Animator animRegador;
    void OnTriggerEnter2D(Collider2D col)
    {
          if(col.gameObject.tag=="Player"){
            transform.SetParent(col.transform);
        }
            
        if(col.tag=="flores"){
            if(!flores){
                 animRegador.enabled=true;
                flores=true;
            }
        }
        if(col.tag=="flores2"){
            if(!flores2){
                animRegador.enabled=true;
                 flores2=true;
            }
        }
    }
    // public void AparecerObjetivo()
    //{
       // textoFinal.text = "Objetivo: Volte para o canteiro e regue as flores";
        
    //}
        void OnTriggerExit2D(Collider2D col)
    {
          if(col.tag=="flores"){
            animRegador.enabled=false;
        }
        // AparecerObjetivo();
    }

}