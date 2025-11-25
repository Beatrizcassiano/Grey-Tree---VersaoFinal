using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioSource somMusica;
    //public AudioSource somEfeitos;

    void Start()
    {
        somMusica.volume = PlayerPrefs.GetFloat("volMusica" , 0.2f);
      //  somEfeitos.volume = PlayerPrefs.GetFloat("volEfeitos" , 0.5f);    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
