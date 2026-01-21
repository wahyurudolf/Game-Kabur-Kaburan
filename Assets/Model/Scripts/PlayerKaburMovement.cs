using UnityEngine;

public class PlayerKaburMovement : MonoBehaviour
{
    public CharacterController controller;
    public Animator animator;

    [Header("Pengaturan Gerak")]
    public float speed = 6f;       // Kecepatan jalan
    public float turnSmoothTime = 0.1f; // Kehalusan putaran badan
    float turnSmoothVelocity;

    [Header("Pengaturan Fisika")]
    public float gravity = -9.81f;
    Vector3 velocity;

    [Header("Pengaturan Dorong Obstacle")]
    public float pushPower = 2.0f; // Kekuatan dorong (bisa diatur di Inspector)

    void Update()
    {
        // --- 1. LOGIKA PERGERAKAN (Sama seperti script lama) ---
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);

            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        // --- 2. LOGIKA GRAVITASI ---
        if(controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // --- 3. TAMBAHAN BARU: LOGIKA MENDORONG ---
    // Fungsi ini dipanggil otomatis oleh Unity saat Character Controller menabrak sesuatu
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Cek benda apa yang ditabrak (ambil Rigidbody-nya)
        Rigidbody body = hit.collider.attachedRigidbody;

        // Jika benda tidak punya Rigidbody ATAU benda itu Static (Kinematic), jangan dorong
        if (body == null || body.isKinematic)
        {
            return;
        }

        // Cek arah dorongan (biar kita tidak mendorong ke bawah/lantai)
        if (hit.moveDirection.y < -0.3)
        {
            return;
        }

        // Hitung arah dorongan (Hanya sumbu X dan Z)
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // Terapkan kecepatan ke benda tersebut
        body.velocity = pushDir * pushPower;
    }
}