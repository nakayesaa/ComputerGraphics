using UnityEngine;

public class player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float jumpForce = 7f;
    public float fallMultiplier = -5f;

    [Header("Look Settings")]
    // Nilai ini mungkin perlu disesuaikan di Inspector (coba nilai yang lebih kecil, mis. 1.0f)
    public float mouseSensitivity = 5f; 
    public Transform cameraHolder;

    private Rigidbody rb;
    private float xRotation = 0f;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Memastikan Rigidbody tidak berputar karena input kamera
        rb.freezeRotation = true; 

        // Mengunci kursor di tengah layar saat bermain
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Input.GetMouseButtonDown(0))
                Cursor.lockState = CursorLockMode.Locked;

            return;
        }

        // 1. Mengontrol Pandangan (Kamera dan Rotasi Pemain)
        Look();

        // 2. Lompatan (Hanya sekali tekan)
        // Menggunakan GetKeyDown untuk aksi sekali tekan
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            Jump();
    }

    void FixedUpdate()
    {
        // 3. Pergerakan Fisik (Dipanggil di FixedUpdate untuk konsistensi)
        Move();
        ExtraGravity();
    }
    void ExtraGravity()
    {
        // Jika pemain tidak di tanah, dan sedang bergerak ke atas, atau mulai turun
        // Catatan: Jika velocity.y > 0, karakter sedang naik (ke atas)
        if (!isGrounded) 
        {
            // Tambahkan gaya tarik ke bawah
            // ForceMode.Acceleration: mengabaikan massa, langsung ke percepatan
            rb.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1), ForceMode.Acceleration);
        }
    }
    void Move()
    {
        // Menggunakan Input.GetKey untuk pergerakan berkelanjutan
        float x = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.W)) 
            z = -1f; // Maju
        if (Input.GetKey(KeyCode.S)) 
            z = 1f; // Mundur
        if (Input.GetKey(KeyCode.A)) 
            x = 1f; // Kiri
        if (Input.GetKey(KeyCode.D)) 
            x = -1f; // Kanan
        
        // Normalisasi diagonal (agar karakter tidak bergerak lebih cepat saat diagonal)
        Vector3 direction = Cursor.lockState == CursorLockMode.Locked
            ? new Vector3(x, 0, z).normalized
            : Vector3.zero;

        Vector3 move = (transform.forward * direction.z + transform.right * direction.x) * moveSpeed;
        
        // Mempertahankan kecepatan vertikal (gravitasi/lompatan)
        Vector3 velocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        rb.linearVelocity = velocity;
    }

void Look()
{
    // Menggunakan GetAxisRaw untuk input mouse mentah yang dapat menyelesaikan error "Axis"
    float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
    float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

    xRotation += mouseY; 
    
    xRotation = Mathf.Clamp(xRotation, -90f, 90f);
    cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

    // Rotasi horizontal pemain (mengubah arah hadap pemain)
    transform.Rotate(Vector3.up * mouseX);
}

    void Jump()
    {
        // Memberikan gaya dorong ke atas
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void OnCollisionStay(Collision collision)
    {
        // basic ground check
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}