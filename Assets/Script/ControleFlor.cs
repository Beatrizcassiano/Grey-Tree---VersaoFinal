using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ControleFlor : MonoBehaviour
{
    public TMP_Text textoFinal;
    public Animator[] animatorFilhos;
    public bool jaPassou = false;

    void Start()
    {
        animatorFilhos = GetComponentsInChildren<Animator>();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("regador"))
        {
            if (!jaPassou)
            {
                StartCoroutine(ativarAnima());
                jaPassou = true;
            }
        }
    }

    IEnumerator ativarAnima()
    {
        foreach (Animator anima in animatorFilhos)
        {
            anima.enabled = true;
        }

        yield return new WaitForSeconds(1f);
        foreach (Animator anima in animatorFilhos)
        {
            anima.enabled = false;
        }

        AparecerObjetivo();
    }

    public void AparecerObjetivo()
    {
        if (jaPassou == true)
        {
            textoFinal.text = "Parece que algo ativou...";
        }
    }
}
