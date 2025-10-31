using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Thiết Lập Spawn")]
    [Tooltip("Kéo Prefab của PowerUp (Hộp quà) vào đây")]
    public GameObject powerUpPrefab;

    [Tooltip("Thời gian (giây) giữa mỗi lần KIỂM TRA spawn")]
    public float checkInterval = 5.0f;

    [Tooltip("Tỷ lệ % (từ 0.0 đến 1.0) spawn thành công mỗi lần kiểm tra")]
    [Range(0.0f, 1.0f)]
    public float spawnChance = 0.1f; // 0.1 = 10%

    [Tooltip("Phạm vi chiều ngang (trục X) mà PowerUp có thể xuất hiện")]
    public float spawnWidth = 20f;

    // --- (MỚI) THÊM CÁC THAM CHIẾU NÀY ---
    [Header("Dependencies")]
    [Tooltip("Kéo GameObject của Player (Tàu) vào đây")]
    public SpaceShipController playerController;
    [Tooltip("Nhanh gấp mấy lần khi boost (giống hệt AsteroidSpawner)")]
    public float boostMultiplier = 2.0f;
    // ----------------------------------------

    // Biến nội bộ
    private float spawnTimer;

    void Start()
    {
        spawnTimer = checkInterval;
    }

    void Update()
    {
        if (powerUpPrefab == null) return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            TrySpawnPowerUp();
            spawnTimer = checkInterval;
        }
    }

    void TrySpawnPowerUp()
    {
        float randomValue = Random.Range(0f, 1f);
        if (randomValue <= spawnChance)
        {
            SpawnPowerUp();
        }
    }

    void SpawnPowerUp()
    {
        // --- 1. TÍNH TOÁN VỊ TRÍ ---
        float randomXOffset = Random.Range(-spawnWidth / 2, spawnWidth / 2);
        Vector2 spawnPosition = new Vector2(transform.position.x + randomXOffset, transform.position.y);

        // --- 2. TẠO POWERUP ---
        GameObject newPowerUp = Instantiate(powerUpPrefab, spawnPosition, Quaternion.identity);

        // --- 3. (MỚI) THIẾT LẬP CHO POWERUP ---
        PowerUp controller = newPowerUp.GetComponent<PowerUp>();
        if (controller != null)
        {
            // Gán tham chiếu để nó biết Player là ai (để kiểm tra boost)
            controller.playerController = this.playerController;
            controller.boostMultiplier = this.boostMultiplier;
        }
    }

    // (Rất hữu ích) Vẽ một đường để bạn thấy phạm vi spawn trong Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 leftPoint = new Vector3(transform.position.x - spawnWidth / 2, transform.position.y, 0);
        Vector3 rightPoint = new Vector3(transform.position.x + spawnWidth / 2, transform.position.y, 0);
        Gizmos.DrawLine(leftPoint, rightPoint);
    }
}
