using UnityEngine;
using UnityEngine.SceneManagement; // Wajib ada untuk pindah scene

public class MainMenuLogic : MonoBehaviour
{
    [Header("Referensi Panel")]
    public GameObject panelMode; // Tarik 'Panel_PilihanMode' ke sini di Inspector

    // ==========================================
    // BAGIAN 1: TOMBOL MENU UTAMA (Start, About, Exit)
    // ==========================================

    public void TekanStart()
    {
        // Munculkan Pop-up Pilihan Mode
        // panelMode.SetActive(true);
        SceneManager.LoadScene("Scene_ModeKabur");
    }

    public void TekanAbout()
    {
        // Karena di gambar belum ada 'Panel_About', kita buat log dulu
        Debug.Log("Membuka Menu About...");
        // Nanti bisa tambahkan: SceneManager.LoadScene("Scene_About");
    }

    public void TekanExit()
    {
        Debug.Log("Keluar dari Game.");
        Application.Quit();
    }

    // ==========================================
    // BAGIAN 2: TOMBOL DI DALAM POP-UP (Mode & Close)
    // ==========================================

    // public void PilihModeKabur()
    // {
    //     SceneManager.LoadScene("Scene_ModeKabur");
    // }

    // public void PilihModeKejar()
    // {
    //     SceneManager.LoadScene("Scene_ModeKejar");
    // }

    // public void PilihModeMultiplayer()
    // {
    //     // Fitur tambahan sesuai gambar Anda
    //     Debug.Log("Mode Multiplayer dipilih (Segera Hadir!)");
    //     // SceneManager.LoadScene("Scene_Multiplayer"); 
    // }

    // public void TekanClosePopUp()
    // {
    //     // Sembunyikan Pop-up
    //     panelMode.SetActive(false);
    // }
}