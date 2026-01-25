using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // WAJIB ADA untuk ubah Teks

public class GameOverUI : MonoBehaviour
{
    [Header("Referensi UI")]
    public GameObject panelGameOver; // Panel Hitam
    public Text teksJudul;           // Tulisan "GAME OVER"

    // --- FUNGSI KALAH (Dipanggil Zombie) ---
    public void MunculkanGameOver()
    {
        // Set tampilan kalah
        teksJudul.text = "Game Over";
        teksJudul.color = Color.red; // Warna Merah

        TampilkanPanel();
    }

    // --- FUNGSI MENANG (Dipanggil Timer) ---
    public void MunculkanMenang()
    {
        // Set tampilan menang
        teksJudul.text = "Selamat!\nAnda Menang"; // \n untuk baris baru
        teksJudul.color = Color.green; // Warna Hijau

        TampilkanPanel();
    }

    // Logika pengunci layar (Sama untuk menang/kalah)
    void TampilkanPanel()
    {
        panelGameOver.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0; // Stop Waktu
    }

    // --- TOMBOL ---
    public void TekanRestart()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void TekanMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}