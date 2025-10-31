using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Header("Tốc Độ")]
    [Tooltip("Tốc độ di chuyển bình thường của background")]
    public float normalScrollSpeed = 2f;
    [Tooltip("Nền sẽ nhanh hơn bao nhiêu lần khi tăng tốc (vd: 2 = nhanh gấp đôi)")]
    public float boostMultiplier = 5f;

    [Header("Đối Tượng")]
    [Tooltip("Kéo đối tượng BG_1 vào đây")]
    public Transform bg1;
    [Tooltip("Kéo đối tượng BG_2 vào đây")]
    public Transform bg2;

    // --- BIẾN MỚI (STATIC) ---
    [HideInInspector]
    public static bool isBoosting { get; private set; } // Biến static để báo trạng thái
    [HideInInspector]
    public static float currentBoostMultiplier { get; private set; } = 1f; // Biến static để lưu hệ số

    // Biến nội bộ
    private float spriteHeight;
    private float loopPointY;
    private float currentScrollSpeed;

    void Start()
    {
        // Đặt tốc độ ban đầu
        currentScrollSpeed = normalScrollSpeed;

        // --- CẬP NHẬT BIẾN STATIC ---
        isBoosting = false;
        currentBoostMultiplier = boostMultiplier; // Gán hệ số cho biến static

        // Tính toán
        spriteHeight = bg1.GetComponent<SpriteRenderer>().bounds.size.y;
        loopPointY = -spriteHeight;
    }

    void Update()
    {
        // Luôn di chuyển bằng tốc độ hiện tại
        bg1.Translate(Vector3.down * currentScrollSpeed * Time.deltaTime);
        bg2.Translate(Vector3.down * currentScrollSpeed * Time.deltaTime);

        // Kiểm tra và lặp lại
        if (bg1.position.y <= loopPointY)
        {
            RepositionBackground(bg1, bg2);
        }
        if (bg2.position.y <= loopPointY)
        {
            RepositionBackground(bg2, bg1);
        }
    }

    private void RepositionBackground(Transform objToMove, Transform otherObj)
    {
        float newY = otherObj.position.y + spriteHeight;
        objToMove.position = new Vector3(objToMove.position.x, newY, objToMove.position.z);
    }

    /// <summary>
    /// Hàm này được PlayerController gọi để thay đổi tốc độ
    /// </summary>
    public void SetBoost(bool boosting)
    {
        // --- CẬP NHẬT BIẾN STATIC ---
        isBoosting = boosting;

        if (isBoosting)
        {
            currentScrollSpeed = normalScrollSpeed * boostMultiplier;
        }
        else
        {
            currentScrollSpeed = normalScrollSpeed;
        }
    }
}