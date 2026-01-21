using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Komponen")]
    public NavMeshAgent agent;
    public Animator animator;      // Masukkan Animator Zombie di sini
    public Transform playerTarget; // Masukkan PlayerKabur di sini

    [Header("Status")]
    public bool gameIsOver = false;

    void Start()
    {
        // Cari pemain otomatis jika lupa dimasukkan manual di Inspector
        if (playerTarget == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) 
            {
                playerTarget = playerObj.transform;
            }
            else
            {
                Debug.LogError("Player tidak ditemukan! Pastikan PlayerKabur punya Tag 'Player'.");
            }
        }
    }

    void Update()
    {
        // Jika game sudah over, stop segalanya
        if (gameIsOver) return;

        // 1. Logika Pengejaran
        if (playerTarget != null)
        {
            agent.SetDestination(playerTarget.position);
        }

        // 2. Logika Animasi
        // Cek apakah Zombie sedang bergerak? (Kecepatannya lebih dari 0.1)
        if (agent.velocity.magnitude > 0.1f)
        {
            animator.SetBool("isCrawling", true); // Jalan/Merangkak
        }
        else
        {
            animator.SetBool("isCrawling", false); // Diam
        }
    }

    // Fungsi Deteksi Tabrakan (Game Over)
    void OnTriggerEnter(Collider other)
    {
        // Jika game sudah selesai, abaikan tabrakan selanjutnya
        if (gameIsOver) return;

        // Cek apakah yang ditabrak adalah Player?
        if (other.CompareTag("Player"))
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameIsOver = true;
        
        // Hentikan Zombie
        agent.isStopped = true; 
        agent.velocity = Vector3.zero;
        
        // Matikan animasi gerak (biar diam saat game over)
        animator.SetBool("isCrawling", false);

        Debug.Log("GAME OVER! ANDA TERTANGKAP!");
        
        // Munculkan cursor mouse lagi (jika disembunyikan)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Hentikan waktu game (Pause)
        Time.timeScale = 0; 
    }
}