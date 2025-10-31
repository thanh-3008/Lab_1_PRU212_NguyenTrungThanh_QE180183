using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Thiết Lập Spawn")]
    [Tooltip("Kéo Prefab của Thiên thạch vào đây")]
    public List<GameObject> asteroids;
    [Tooltip("Thời gian (giây) giữa mỗi lần spawn (TỐC ĐỘ GỐC)")]
    public float spawnInterval = 1.5f;
    [Tooltip("Phạm vi chiều ngang (trục X) mà thiên thạch có thể xuất hiện")]
    public float spawnWidth = 20f;

    [Header("Độ Khó (Máu Tăng Dần)")]
    [Tooltip("Lượng máu CƠ BẢN của thiên thạch")]
    public float baseAsteroidHealth = 30f;
    [Tooltip("Máu sẽ tăng thêm bao nhiêu MỖI GIÂY")]
    public float healthIncreasePerSecond = 0.5f;

    [Header("Tăng Tốc (Boost)")] // (MỚI)
    [Tooltip("Kéo GameObject của Player (Tàu) vào đây")]
    public SpaceShipController playerController; // (MỚI)
    [Tooltip("Nhanh gấp mấy lần khi boost (ví dụ: 2.0 = nhanh gấp đôi)")]
    public float boostMultiplier = 2.0f; // (MỚI)

    // Biến nội bộ
    private float spawnTimer;

    void Start()
    {
        // Bắt đầu hẹn giờ cho lần spawn đầu tiên
        spawnTimer = spawnInterval;
    }

    void Update()
    {
        // Không làm gì nếu chưa gán prefab
        if (asteroids.Count == 0) return;

        // --- (MỚI) TÍNH TOÁN KHOẢNG THỜI GIAN SPAWN ---
        // 1. Lấy thời gian gốc
        float currentSpawnInterval = spawnInterval;

        // 2. Kiểm tra xem Player có tồn tại VÀ có đang boost không
        if (playerController != null && playerController.IsBoosting)
        {
            // Nếu có, chia thời gian cho hệ số để nhanh hơn
            currentSpawnInterval = spawnInterval / boostMultiplier;
        }
        // ---------------------------------------------

        // Đếm ngược thời gian
        spawnTimer -= Time.deltaTime;

        // Khi hết thời gian
        if (spawnTimer <= 0f)
        {
            // 1. Gọi hàm tạo thiên thạch
            SpawnAsteroid();

            // 2. Đặt lại đồng hồ (SỬ DỤNG BIẾN MỚI)
            spawnTimer = currentSpawnInterval;
        }
    }

    void SpawnAsteroid()
    {
        // --- 1. TÍNH TOÁN VỊ TRÍ ---
        float randomXOffset = Random.Range(-spawnWidth / 2, spawnWidth / 2);
        Vector2 spawnPosition = new Vector2(transform.position.x + randomXOffset, transform.position.y);

        // --- 2. TÍNH TOÁN MÁU (QUAN TRỌNG) ---
        float healthBonus = Time.time * healthIncreasePerSecond;
        float newHealth = baseAsteroidHealth + healthBonus;
        int indexRandom = Random.Range(0, asteroids.Count);
        GameObject asteroidPrefab = asteroids[indexRandom];

        // --- 3. TẠO THIÊN THẠCH ---
        GameObject newAsteroid = Instantiate(asteroidPrefab, spawnPosition, Quaternion.identity);

        // --- 4. THIẾT LẬP MÁU CHO THIÊN THẠCH ---
        AsteroidController controller = newAsteroid.GetComponent<AsteroidController>();

        if (controller != null)
        {
            controller.health = newHealth;
        }
        else
        {
            Debug.LogError("Prefab thiên thạch không có script 'AsteroidController'!");
        }
    }

    // (Rất hữu ích) Vẽ một đường để bạn thấy phạm vi spawn trong Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 leftPoint = new Vector3(transform.position.x - spawnWidth / 2, transform.position.y, 0);
        Vector3 rightPoint = new Vector3(transform.position.x + spawnWidth / 2, transform.position.y, 0);
        Gizmos.DrawLine(leftPoint, rightPoint);
    }
}