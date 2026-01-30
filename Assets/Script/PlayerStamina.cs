using UnityEngine;
using UnityEngine.UI;

public class PlayerStamina : MonoBehaviour
{
    [Header("Setting Stamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public Slider staminaSlider; // Masukkan UI Slider di sini
    public float penguranganPerDetik = 5f; // Semakin besar, cepat habis

    [Header("Pengaruh ke Speed")]
    public PlayerKaburMovement scriptGerak; // Script gerak player (sesuaikan namanya)
    public float speedMaksimal = 8f; // Kecepatan saat stamina penuh
    public float speedMinimal = 2f;  // Kecepatan saat stamina habis (jangan 0 biar gak macet)

    void Start()
    {
        currentStamina = maxStamina;
        
        // Cari script gerak otomatis jika lupa dipasang manual
        if (scriptGerak == null) 
            scriptGerak = GetComponent<PlayerKaburMovement>();
    }

    void Update()
    {
        // 1. Logika Pengurangan Stamina (Hanya saat bergerak)
        // Cek apakah player menekan WASD
        bool isMoving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;

        if (isMoving && currentStamina > 0)
        {
            currentStamina -= penguranganPerDetik * Time.deltaTime;
        }

        // Batasi Stamina agar tidak minus atau lebih dari 100
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        // 2. Update UI Slider
        if (staminaSlider != null)
        {
            staminaSlider.value = currentStamina;
        }

        // 3. Ubah Kecepatan Berdasarkan Sisa Stamina
        AturKecepatan();
    }

    void AturKecepatan()
    {
        // Hitung persentase stamina (0.0 sampai 1.0)
        float rasio = currentStamina / maxStamina;

        // Rumus Lerp: Mengubah speed secara halus antara Min dan Max berdasarkan rasio
        // Jika stamina 100%, speed = Maksimal. Jika 0%, speed = Minimal.
        if (scriptGerak != null)
        {
            // ASUMSI: Di script 'PlayerKaburMovement' kamu ada variabel public bernama 'speed'
            // Jika nama variabelnya beda (misal: moveSpeed), ganti kata 'speed' di bawah ini
            scriptGerak.speed = Mathf.Lerp(speedMinimal, speedMaksimal, rasio);
        }
    }

    // Fungsi ini dipanggil oleh Objek Makanan/Racun
    public void UbahStamina(float jumlah)
    {
        currentStamina += jumlah;
        // Logika visual atau suara bisa ditambah di sini
    }
}