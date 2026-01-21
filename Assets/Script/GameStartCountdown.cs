using UnityEngine;
using UnityEngine.UI; // Wajib untuk UI Text
using System.Collections;

public class GameStartCountdown : MonoBehaviour
{
    [Header("UI Referensi")]
    public Text countdownText; // Masukkan Text_Countdown di sini
    public GameObject panelGameUI; // (Opsional) Jika ingin menyembunyikan UI lain saat hitung mundur

    [Header("Objek yang Dikunci")]
    public PlayerKaburMovement playerScript; // Script gerak Pemain
    public EnemyAI enemyScript;              // Script gerak Musuh
    public GameTimer timerScript;            // Script Waktu Game (agar timer 60s tidak jalan dulu)

    void Start()
    {
        StartCoroutine(MulaiHitungMundur());
    }

    IEnumerator MulaiHitungMundur()
    {
        // 1. KUNCI SEMUA PERGERAKAN DI AWAL
        // Matikan script gerak pemain dan musuh
        if (playerScript != null) playerScript.enabled = false;
        if (enemyScript != null) enemyScript.enabled = false;
        
        // Matikan timer game (biar adil)
        if (timerScript != null) timerScript.enabled = false;

        // 2. MULAI HITUNGAN
        
        // Angka 3
        countdownText.text = "3";
        countdownText.gameObject.SetActive(true);
        // Mainkan Audio "Beep" disini jika ada
        yield return new WaitForSeconds(1f); // Tunggu 1 detik

        // Angka 2
        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        // Angka 1
        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        // Angka GO!
        countdownText.text = "LARI!";
        yield return new WaitForSeconds(0.5f);

        // 3. LEPAS KUNCIAN (GAME MULAI)
        countdownText.gameObject.SetActive(false); // Sembunyikan teks

        if (playerScript != null) playerScript.enabled = true;
        if (enemyScript != null) enemyScript.enabled = true;
        if (timerScript != null) timerScript.enabled = true;
    }
}