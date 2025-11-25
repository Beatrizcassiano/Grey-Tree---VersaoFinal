using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class PortalTp : MonoBehaviour
{
    //public GameObject Portal;
    public ControleFlor flor;
    public SpriteRenderer sr; 
    public Collider2D colisor;
     void Start(){
        sr.color=new Color(1f,1f,1f,0.3f);
        colisor.enabled=false;
     }

     void Update(){
        if(flor.jaPassou){
        sr.color=new Color(1f,1f,1f,1f);
        colisor.enabled=true;
        }
     }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.tag=="Player")
        SceneManager.LoadScene("FuturoCutscene");
    }


}
