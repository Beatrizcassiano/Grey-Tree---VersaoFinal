using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Robo : MonoBehaviour

{

    [SerializeField] private float distanciaVer = 4f;   // Distância para "ver" o player

    [SerializeField] private float distanciaPerder = 8f; // Distância para "perder" o player

    [SerializeField] private int velocidade = 3;         // Velocidade de perseguição



    public Sprite[] spritesDirecao = new Sprite[4];

    [SerializeField] private Transform pontoTeleporte; // Arraste aqui o ponto de destino

    // Referências internas

    private Transform pegar;          // Transform do Player

    private SpriteRenderer sr;   // SpriteRenderer da meleca

    // Estado

    public float distanciaAtePlayer; // só pra você visualizar no Inspector

    private bool vendoPlayer = false;

    // (Opcional) para evitar múltiplos teleportes instantâneos

    [SerializeField] private float tempoProtecaoTeleporte = 0.2f;

    private float tempoUltimoTeleporte = -999f;

    private void Awake()

    {

        sr = GetComponent<SpriteRenderer>();

        pegar = GameObject.FindWithTag("Player").GetComponent<Transform>();

    }

    private void Update()

    {

        // Calcula a distância atual

        distanciaAtePlayer = Vector2.Distance(transform.position, pegar.position);

        // Liga/desliga perseguição baseado nas distâncias

        if (distanciaAtePlayer < distanciaVer)

        {

            vendoPlayer = true;

        }

        else if (distanciaAtePlayer > distanciaPerder)

        {

            vendoPlayer = false;

        }

        // Segue o player se estiver "vendo"

        if (vendoPlayer)

        {

            SeguirPlayer();

        }

    }

    private void SeguirPlayer()

    {

        Vector2 pos = transform.position;

        Vector2 destino = pegar.position;

        Vector2 direcao = (destino - pos).normalized;

        transform.position = Vector2.MoveTowards(pos, destino, velocidade * Time.deltaTime);

        AtualizarSprite(direcao);

    }

    private void AtualizarSprite(Vector2 direcao)

    {

        if (Mathf.Abs(direcao.x) > Mathf.Abs(direcao.y))

        {

            // Horizontal

            if (direcao.x > 0f)

            {

                sr.sprite = spritesDirecao[3];

            }

            else

            {

                sr.sprite = spritesDirecao[2];

            }

        }

        else

        {

            if (direcao.y > 0f)

            {

                sr.sprite = spritesDirecao[0];

            }

            else

            {

                sr.sprite = spritesDirecao[1];

            }

        }

    }

    private void OnCollisionEnter2D(Collision2D colisao)

    {

        if (colisao.gameObject.CompareTag("Player"))

        {

            colisao.transform.position = pontoTeleporte.position;

        }

    }

}

