using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Thiết Lập Đạn")]
    [Tooltip("Tốc độ đạn bay")]
    public float moveSpeed = 15f;

    [Tooltip("Thời gian (giây) đạn tự hủy nếu bay ra khỏi màn hình")]
    public float lifeTime = 3f;

    // Biến này sẽ được script 'GunController' gán giá trị khi bắn
    public float damageAmount;

    void Start()
    {
        // Tự hủy sau 3 giây để tránh đạn bay vô tận
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Di chuyển đạn về phía trước (trục Y dương)
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
    }

    // Hàm này được gọi khi đạn va chạm (trigger) với một vật khác
    private void OnTriggerEnter2D(Collider2D other)
    {
        // --- BƯỚC QUAN TRỌNG ---
        // 1. Kiểm tra xem vật va chạm có phải là "Asteroid" không
        if (other.CompareTag("Asteroid"))
        {
            // 2. Lấy script AsteroidController từ vật đó
            // (Chúng ta giả định bạn có script tên 'AsteroidController' trên thiên thạch)
            AsteroidController controller = other.GetComponent<AsteroidController>();

            if (controller != null)
            {
                // 3. Gọi hàm TakeDamage trên thiên thạch
                controller.TakeDamage(damageAmount);
            }

            // 4. Phá hủy viên đạn ngay lập tức
            Destroy(gameObject);
        }
    }
}