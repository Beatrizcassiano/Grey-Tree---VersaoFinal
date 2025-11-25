using UnityEngine;
using TMPro;

public class GametimeControle : MonoBehaviour
{
    public float timeRemaining = 60f;
    public bool timerRunning = false;
    public TMP_Text textoTimer;

    private void Start()
    {
        timerRunning = false;
    }

    void Update()
    {
        if (timerRunning)
        {
            Debug.Log("rodou");
            timeRemaining -= Time.deltaTime;
            textoTimer.text = "Tempo: " + Mathf.CeilToInt(timeRemaining) + "s";

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                timerRunning = false;
                Debug.Log("Tempo acabou!");
                // Aqui você pode chamar o Game Over, etc.
            }
        }
    }

}
