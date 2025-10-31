using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("Thiết Lập Súng")]
    [Tooltip("Kéo Prefab của Đạn (có script BulletController) vào đây")]
    public GameObject bulletPrefab;

    [Tooltip("Sát thương mỗi viên đạn gây ra")]
    public float bulletDamage = 10f;

    [Tooltip("Thời gian (giây) giữa mỗi phát bắn (0.25 = 4 phát/giây)")]
    public float fireRate = 0.25f;

    [Header("Nâng Cấp Đạn (MỚI)")]
    [Tooltip("Khoảng cách 2 viên đạn song song (cho 2 đạn)")]
    public float parallelOffset = 0.3f;

    [Tooltip("Tổng góc bắn tối đa (cho 3+ đạn)")]
    public float maxSpreadAngle = 30.0f;

    // Biến nội bộ
    private float fireTimer;

    // (MỚI) Biến theo dõi cấp độ súng, bắt đầu từ 1
    private int currentBulletLevel = 1;

    void Update()
    {
        // Đếm ngược thời gian hồi chiêu
        if (fireTimer > 0)
        {
            fireTimer -= Time.deltaTime;
        }

        // Kiểm tra nếu người chơi nhấn nút "Fire1" (Chuột Trái/Ctrl) và súng đã hồi
        if (Input.GetButton("Fire1") && fireTimer <= 0f)
        {
            // Bắn!
            Fire();

            // --- 🚀 AUDIO MỚI KHI BẮN ---
            // Đặt ở đây để đảm bảo âm thanh phát 1 lần
            // mỗi khi bắn, tuân theo fireRate
            if (AudioManagement.Instance != null)
            {
                AudioManagement.Instance.PlaySFX(AudioManagement.Instance.amThanhDan);
            }
            // ---------------------------

            // Đặt lại thời gian hồi chiêu
            fireTimer = fireRate;
        }
    }

    // --- (MỚI) HÀM NÂNG CẤP SÚNG ---
    // Hàm này sẽ được gọi bởi SpaceShipController
    public void UpgradeGun()
    {
        currentBulletLevel++;
        // (Tùy chọn) Bạn có thể giới hạn số đạn tối đa
        // currentBulletLevel = Mathf.Min(currentBulletLevel, 10); 
    }

    // --- (MỚI) HÀM GIẢM CẤP SÚNG ---
    // Hàm này sẽ được gọi bởi SpaceShipController
    public void DowngradeGun()
    {
        currentBulletLevel--;
        // Đảm bảo đạn không bao giờ dưới 1
        currentBulletLevel = Mathf.Max(currentBulletLevel, 1);
    }

    // --- (MỚI) HÀM BẮN ĐÃ ĐƯỢC NÂNG CẤP ---
    void Fire()
    {
        if (bulletPrefab == null) return;

        // (Âm thanh đã được chuyển lên hàm Update
        // để đảm bảo nó chỉ phát 1 lần theo fireRate)

        // --- LOGIC BẮN MỚI ---
        if (currentBulletLevel == 1)
        {
            // BẮN 1 ĐẠN: Bắn thẳng như bình thường
            SpawnBullet(transform.position, transform.rotation);
        }
        else if (currentBulletLevel == 2)
        {
            // BẮN 2 ĐẠN: Song song
            // Lấy vị trí bên trái/phải của nòng súng
            Vector3 leftPos = transform.position - (transform.right * parallelOffset / 2);
            Vector3 rightPos = transform.position + (transform.right * parallelOffset / 2);

            SpawnBullet(leftPos, transform.rotation);
            SpawnBullet(rightPos, transform.rotation);
        }
        else // 3 đạn trở lên
        {
            // BẮN 3+ ĐẠN: Bắn tỏa
            int numBullets = currentBulletLevel;

            // Tính toán góc bắt đầu và góc cho mỗi bước
            float startAngle = -maxSpreadAngle / 2;

            // (numBullets - 1) vì 3 đạn chỉ có 2 khoảng cách
            float angleStep = maxSpreadAngle / (numBullets - 1);

            for (int i = 0; i < numBullets; i++)
            {
                // Tính góc xoay cho viên đạn này
                float currentAngle = startAngle + (i * angleStep);

                // Tạo một vòng xoay (Quaternion) từ góc đó (xoay quanh trục Z)
                Quaternion spreadRotation = Quaternion.Euler(0, 0, currentAngle);

                // Áp dụng góc xoay này vào góc xoay hiện tại của nòng súng
                Quaternion finalRotation = transform.rotation * spreadRotation;

                SpawnBullet(transform.position, finalRotation);
            }
        }
    }

    // --- (MỚI) HÀM HỖ TRỢ ĐỂ TẠO ĐẠN ---
    // (Tách ra để tránh lặp code)
    void SpawnBullet(Vector3 position, Quaternion rotation)
    {
        // 1. Tạo ra (Instantiate) một viên đạn
        GameObject newBullet = Instantiate(bulletPrefab, position, rotation);

        // 2. Lấy script BulletController từ viên đạn vừa tạo
        BulletController bullet = newBullet.GetComponent<BulletController>();

        if (bullet != null)
        {
            // 3. Gán sát thương từ súng cho viên đạn
            bullet.damageAmount = this.bulletDamage;
        }
    }
}