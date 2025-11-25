using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class ControleDialogo : MonoBehaviour
{

    public GameObject caixaDialogo;

    public Image expressaoPersonagem;

    public TextMeshProUGUI nomePersonagem;

    public TextMeshProUGUI falaPersonagem;


    private DIalogo dialogoAtual;
    public bool finalDiag=false;

    int indice;

    Queue<string> filaDialogo;

    public void iniciarDialogo(DIalogo dialogo)
    {

        caixaDialogo.SetActive(true);
        filaDialogo = new Queue<string>();
        dialogoAtual = dialogo;
        indice = 0;
        finalDiag = false;
        proximoDialogo();

    }

    public void proximoDialogo()
    {

        Debug.Log("inicio dialogo");
        if (filaDialogo.Count == 0)
        {
            Debug.Log("lista dialogo  = " + dialogoAtual.falas.Length);

            if (indice < dialogoAtual.falas.Length)
            {

                expressaoPersonagem.sprite = dialogoAtual.falas[indice].personagem.expressoesPersonagem[dialogoAtual.falas[indice].IdExpressao];
                expressaoPersonagem.type=Image.Type.Simple;
                expressaoPersonagem.preserveAspect = true;

                nomePersonagem.text = dialogoAtual.falas[indice].personagem.nomePersonagem;

                foreach (string textoFalas in dialogoAtual.falas[indice].textoFalas)
                {
                    filaDialogo.Enqueue(textoFalas);
                }
                indice++;

            }
            else
            {
                Debug.Log("acabpu o dialog");
                finalDiag = true;
                caixaDialogo.SetActive(false);

                return;
            }


        }
        falaPersonagem.text = filaDialogo.Dequeue();

    }

}
