using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public float waktuTersisa = 60f; // Waktu permainan (detik)
    private bool gameEnded = false;

    void Update()
    {
        if (gameEnded) return;

        if (waktuTersisa > 0)
        {
            waktuTersisa -= Time.deltaTime;
        }
        else
        {
            if (!gameEnded)
            {
                gameEnded = true;
                Debug.Log("Waktu Habis! Survivor Menang!");

                // Cari script UI dan panggil fungsi MENANG
                GameOverUI uiScript = FindObjectOfType<GameOverUI>();
                if (uiScript != null)
                {
                    uiScript.MunculkanMenang();
                }
            }
        }
    }

    void OnGUI()
    {
        // Menampilkan waktu sederhana di pojok kiri atas
        GUI.color = Color.red;
        GUI.Label(new Rect(10, 10, 200, 40), "Sisa Waktu: " + Mathf.Round(waktuTersisa));
    }
}