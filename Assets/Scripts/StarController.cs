using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class StarController : MonoBehaviour
{
    [Tooltip("Tốc độ hộp quà rơi xuống")]
    public float moveSpeed = 3f;

    // --- Biến này sẽ được Spawner gán giá trị ---
    [HideInInspector]
    public SpaceShipController playerController;
    
    public float boostMultiplier = 5f; // Mặc định là 1 (không boost)

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Đặt Rigidbody là Kinematic
        rb.isKinematic = true;

        // Gắn Collider là Trigger
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Update()
    {
        // --- LOGIC DI CHUYỂN (Giống hệt Asteroid/Star) ---
        // 1. Tính hệ số tốc độ
        float currentSpeedMultiplier = 1f; // Tốc độ gốc

        // 2. Kiểm tra xem có Player VÀ Player có đang boost không
        if (playerController != null && playerController.IsBoosting)
        {
            // Nếu có, dùng hệ số boost
            currentSpeedMultiplier = boostMultiplier;
        }

        // 3. Tính tốc độ cuối cùng
        float finalSpeed = moveSpeed * currentSpeedMultiplier;

        // 4. Áp dụng tốc độ vào Rigidbody
        rb.linearVelocity = Vector2.down * finalSpeed;
    }

    // Tự hủy nếu bay ra khỏi màn hình
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
