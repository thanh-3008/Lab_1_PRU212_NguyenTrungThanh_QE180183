using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class AsteroidController : MonoBehaviour
{
    [Header("Chỉ Số Thiên Thạch")]
    [Tooltip("Máu của thiên thạch (sẽ bị ghi đè bởi Spawner)")]
    // (MỚI) Biến này BẮT BUỘC PHẢI CÓ để Spawner và TakeDamage hoạt động
    public float health = 30f;

    [Tooltip("Sát thương gây ra cho player khi va chạm")]
    public float damageAmount = 25f;

    [Header("Di Chuyển & Xoay")]
    [Tooltip("Tốc độ di chuyển CƠ BẢN (hướng xuống)")]
    public float baseMoveSpeed = 4f;
    [Tooltip("Tốc độ xoay (tạo hiệu ứng xoay vòng)")]
    public float rotationSpeed = 100f;

    [Header("Dependencies (MỚI)")]
    [Tooltip("Kéo GameObject chứa script UpdateBarHp (thanh máu con) vào đây")]
    public UpdateBarHp hpBarUI; // (MỚI) Tham chiếu đến thanh máu

    private Rigidbody2D rb;
    private float maxHealth; // (MỚI) Biến để lưu máu tối đa

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // (MỚI) Lưu lại giá trị máu tối đa (mà Spawner đã gán)
        // để tính toán fillAmount
        maxHealth = health;

        // (MỚI) Cập nhật thanh máu lần đầu tiên
        if (hpBarUI != null)
        {
            hpBarUI.updateBarHp(health, maxHealth);
        }

        // 1. Đẩy thiên thạch đi xuống
        rb.linearVelocity = Vector2.down * baseMoveSpeed;

        // 2. Tạo hiệu ứng xoay vòng
        rb.angularVelocity = rotationSpeed;
    }

    void Update()
    {
        // 1. Kiểm tra trạng thái boost từ BackgroundScroller

        float speedMultiplier = 1f; // Mặc định là 1 (không nhân)



        if (BackgroundScroller.isBoosting)

        {

            // Nếu đang boost, lấy hệ số boost

            speedMultiplier = BackgroundScroller.currentBoostMultiplier;

        }



        // 2. Tính toán tốc độ cuối cùng

        float finalSpeed = baseMoveSpeed * speedMultiplier;



        // 3. Cập nhật vận tốc của Rigidbody, giữ nguyên hướng đi xuống

        rb.linearVelocity = Vector2.down * finalSpeed;
    }

    // --- (HÀM CŨ ĐÃ ĐƯỢC CẬP NHẬT) ---
    public void TakeDamage(float amount)
    {
        health -= amount;
        health = Mathf.Clamp(health, 0, maxHealth); // Đảm bảo máu không < 0

        // (MỚI) Cập nhật thanh máu SAU KHI nhận sát thương
        if (hpBarUI != null)
        {
            hpBarUI.updateBarHp(health, maxHealth);
        }

        if (health <= 0)
        {
            Die();
        }
    }

    #region // --- CÁC HÀM CŨ (ĐÃ THÊM AUDIO) ---
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SpaceShipController player = other.gameObject.GetComponent<SpaceShipController>();
            if (player != null)
            {
                player.TakeDamage(damageAmount);
            }
            // LƯU Ý: Âm thanh va chạm với Player đã được xử lý
            // bên script SpaceShipController, nên chúng ta không
            // gọi âm thanh ở đây để tránh bị lặp (double audio).
            Destroy(gameObject);
        }
    }

    void Die()
    {
        Debug.Log("Thiên thạch đã bị phá hủy!");

        // --- 🚀 AUDIO MỚI KHI THIÊN THẠCH CHẾT (VÌ BỊ BẮN) ---
        if (AudioManagement.Instance != null)
        {
            AudioManagement.Instance.PlaySFX(AudioManagement.Instance.asteroidDestroy);
        }
        // --------------------------------------------------

        Destroy(gameObject);
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject, 1f);
    }
    #endregion
}