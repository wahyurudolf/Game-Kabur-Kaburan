using UnityEngine;

public class ItemRandom : MonoBehaviour
{
    public enum TipeItem { MakananPenambah, RacunPengurang }
    public TipeItem tipe;

    [Header("Setting Efek")]
    public float jumlahEfek = 30f; // Berapa stamina yang ditambah/dikurang

    [Header("Area Respawn")]
    public float areaX = 9f; // Sesuaikan dengan lebar arena kamu
    public float areaZ = 9f; // Sesuaikan dengan panjang arena kamu

    void Start()
    {
        // Pindah ke posisi acak saat game mulai
        PindahPosisiAcak();
    }

    void OnTriggerEnter(Collider other)
    {
        // Cek jika yang nabrak adalah Player (Pastikan Tag Player sudah diset!)
        if (other.CompareTag("Player"))
        {
            PlayerStamina staminaScript = other.GetComponent<PlayerStamina>();

            if (staminaScript != null)
            {
                if (tipe == TipeItem.MakananPenambah)
                {
                    staminaScript.UbahStamina(jumlahEfek); // Tambah Stamina
                    Debug.Log("Dapat Makanan! Stamina Naik.");
                }
                else
                {
                    staminaScript.UbahStamina(-jumlahEfek); // Kurang Stamina (Racun)
                    Debug.Log("Kena Racun! Stamina Turun.");
                }

                // Setelah diambil, jangan hancurkan (Destroy), tapi pindahkan saja
                PindahPosisiAcak();
            }
        }
    }

    void PindahPosisiAcak()
    {
        float radiusArena = 9f; // Jari-jari area spawn
        float radiusCek = 0.5f; // Ukuran item (seberapa luas ruang kosong yg dibutuhkan)
        int maxPercobaan = 10;  // Berapa kali boleh mencoba mencari (biar gak infinite loop)
        
        Vector3 posisiBaru = Vector3.zero;
        bool ketemuPosisiAman = false;

        // Loop mencoba mencari posisi
        for (int i = 0; i < maxPercobaan; i++)
        {
            // 1. Tentukan Titik Acak dalam Lingkaran
            Vector2 acak = Random.insideUnitCircle * radiusArena;
            posisiBaru = new Vector3(acak.x, 1f, acak.y); // Y=1 agar di atas lantai

            // 2. CEK FISIKA: Apakah di titik 'posisiBaru' ada benda ber-layer "Obstacle"?
            // Kita pakai tanda seru (!) artinya "JIKA TIDAK ADA OBSTACLE"
            if (!Physics.CheckSphere(posisiBaru, radiusCek, LayerMask.GetMask("Obstacle")))
            {
                ketemuPosisiAman = true;
                break; // Berhenti mengulang, kita sudah dapat posisi bagus!
            }
        }

        // 3. Terapkan Posisi
        if (ketemuPosisiAman)
        {
            transform.position = posisiBaru;
        }
        else
        {
            Debug.Log("Gagal menemukan tempat kosong setelah 10x percobaan!");
            // Opsional: Tetap spawn di percobaan terakhir daripada item hilang
            transform.position = posisiBaru; 
        }
    }
}