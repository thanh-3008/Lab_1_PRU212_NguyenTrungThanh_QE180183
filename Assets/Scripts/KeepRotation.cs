using UnityEngine;

/// <summary>
/// Script này buộc đối tượng (Thanh Máu) phải đi theo "cha" (Thiên Thạch).
/// Nó sẽ CỐ ĐỊNH vị trí X, CHỈ CẬP NHẬT vị trí Y, và HỦY BỎ mọi góc xoay.
/// </summary>
public class HealthBarFollow : MonoBehaviour
{
    [Tooltip("Khoảng cách thanh máu nằm BÊN TRÊN thiên thạch")]
    public float verticalOffset = - 1.0f;

    // Biến nội bộ
    private Transform parentTransform;
    private Quaternion fixedRotation;

    void Start()
    {
        // Lấy "cha" (thiên thạch) của thanh máu này
        parentTransform = transform.parent;

        if (parentTransform == null)
        {
            Debug.LogError("LỖI: Thanh máu này phải là 'con' (child) của một thiên thạch!", gameObject);
            enabled = false; // Tắt script này đi nếu không có cha
            return;
        }

        // Lưu góc xoay = 0 độ
        fixedRotation = Quaternion.identity; // Quaternion.Euler(0, 0, 0)
    }

    // Dùng LateUpdate để chạy SAU KHI thiên thạch đã di chuyển và xoay
    void LateUpdate()
    {
        if (parentTransform == null) return;

        // --- 1. XỬ LÝ VỊ TRÍ ---

        // Tính toán vị trí mới
        // Lấy Vị Trí X của cha
        // Lấy Vị Trí Y của cha + thêm một khoảng offset
        Vector3 newPosition = new Vector3(
            parentTransform.position.x,
            parentTransform.position.y + verticalOffset,
            transform.position.z // Giữ nguyên trục Z (thường là 0 hoặc -1 cho UI)
        );

        // Áp đặt vị trí mới này cho thanh máu
        // Bất kể cha xoay thế nào, thanh máu sẽ luôn nằm chính giữa (trục X)
        // và bên trên (trục Y) của cha.
        transform.position = newPosition;

        // --- 2. XỬ LÝ XOAY ---

        // Áp đặt góc xoay cố định (0 độ)
        // Ghi đè lên mọi góc xoay mà "cha" (thiên thạch) cố gắng truyền cho nó
        transform.rotation = fixedRotation;
    }
}