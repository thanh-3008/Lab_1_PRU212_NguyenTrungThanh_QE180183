using UnityEngine;

public class SpaceShipController : MonoBehaviour
{
    [Header("Player Movement")]
    public float moveSpeed = 8f;

    [Header("Player Tilting")]
    public float maxTiltAngle = 15f;
    public float tiltSpeed = 5f;

    [Header("Player Health")]
    public float maxHeal = 100f; // (ĐÃ SỬA) Tên biến là 'maxHeal' (chữ 'H' hoa)
    private float currentHeal; // (ĐÃ SỬA) Tên biến là 'currentHeal' (chữ 'H' hoa)
    public float asteroidCollisionDamage = 25f;

    // (MỚI) Thêm biến điểm cho item "Score"
    [Header("Scoring")]
    [Tooltip("Số điểm nhận được khi va chạm với item có tag 'Score'")]
    public int scorePickupAmount = 50;

    [Header("Dependencies")]
    public BackgroundScroller bgScroller;

    // (ĐÃ SỬA) Tên class phải là 'UpdateBarHp' (giống tên file script)
    [Tooltip("KÉO GAMEOBJECT CHỨA SCRIPT 'UpdateBarHp' (UI) VÀO ĐÂY")]
    public HP hpBarUI; // (ĐÃ SỬA) Tên class là 'HP'

    [Tooltip("Kéo GameObject chứa script GunController vào đây")]
    public GunController gunController;

    public bool IsBoosting { get; private set; }
    private Camera mainCamera;
    private float minX, maxX, minY, maxY;
    private float shipHalfWidth, shipHalfHeight;

    void Start()
    {
        mainCamera = Camera.main;
        currentHeal = maxHeal;
        IsBoosting = false;
        CalculateScreenBoundaries();

        if (hpBarUI != null)
        {
            // (ĐÃ SỬA) Tên hàm là 'CapNhatThanhMau' (chữ 'C' hoa)
            hpBarUI.CapNhatThanhMau(currentHeal, maxHeal);
        }
        else
        {
            Debug.LogError("CHƯA GÁN 'hpBarUI' TRÊN PLAYERCONTROLLER!", this.gameObject);
        }

        if (gunController == null)
        {
            Debug.LogError("Chưa gán GunController cho SpaceShipController!", this.gameObject);
        }
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        HandleMovement(moveX, moveY);
        HandleBoosting();
        HandleTilting(moveX);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        currentHeal -= damageAmount;
        currentHeal = Mathf.Clamp(currentHeal, 0, maxHeal);

        if (hpBarUI != null)
        {
            // (ĐÃ SỬA) Tên hàm là 'CapNhatThanhMau' (chữ 'C' hoa)
            hpBarUI.CapNhatThanhMau(currentHeal, maxHeal);
        }

        if (currentHeal <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player đã chết!");
        gameObject.SetActive(false);

        // --- 🚀 AUDIO MỚI KHI CHẾT ---
        if (AudioManagement.Instance != null)
        {
            AudioManagement.Instance.StopMusic(); // Dừng nhạc nền
            AudioManagement.Instance.PlaySFX(AudioManagement.Instance.gameOver); // Phát âm thanh game over
        }
        // -------------------------

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowGameOver();
        }
    }

    void HandleMovement(float moveX, float moveY)
    {
        Vector3 moveDirection = new Vector3(moveX, moveY, 0);
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX + shipHalfWidth, maxX - shipHalfWidth);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY + shipHalfHeight, maxY - shipHalfHeight);
        transform.position = clampedPosition;
    }

    void HandleTilting(float moveX)
    {
        float targetAngleZ = -moveX * maxTiltAngle;
        float currentAngleZ = transform.eulerAngles.z;
        float newAngleZ = Mathf.LerpAngle(currentAngleZ, targetAngleZ, tiltSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, newAngleZ);
    }

    void HandleBoosting()
    {
        if (bgScroller == null)
        {
            Debug.LogWarning("Chưa gán BackgroundScroller cho PlayerController!");
            return;
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            bgScroller.SetBoost(true);
            IsBoosting = true;
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            bgScroller.SetBoost(false);
            IsBoosting = false;
        }
    }

    void CalculateScreenBoundaries()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            shipHalfWidth = sr.bounds.extents.x;
            shipHalfHeight = sr.bounds.extents.y;
        }
        else
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                shipHalfWidth = col.bounds.extents.x;
                shipHalfHeight = col.bounds.extents.y;
            }
        }
        minX = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;
        maxX = mainCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
        minY = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;
        maxY = mainCamera.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;
    }

    // --- (ĐÃ CẬP NHẬT) HÀM XỬ LÝ VA CHẠM VỚI AUDIO ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Lấy Instance của AudioManagement
        AudioManagement am = AudioManagement.Instance;

        if (other.CompareTag("PowerUp"))
        {
            if (gunController != null)
            {
                gunController.UpgradeGun();
            }

            // --- 🚀 AUDIO MỚI KHI ĂN POWERUP ---
            if (am != null)
            {
                am.PlaySFX(am.buff);
            }
            // ---------------------------------

            Destroy(other.gameObject);
        }
        if (other.CompareTag("Asteroid"))
        {
            if (gunController != null)
            {
                gunController.DowngradeGun();
            }

            // --- 🚀 AUDIO MỚI KHI VA CHẠM THIÊN THẠCH ---
            if (am != null)
            {
                // Phát âm thanh thiên thạch bị phá hủy
                am.PlaySFX(am.asteroidDestroy);
            }
            // ------------------------------------------

            Destroy(other.gameObject);
        }

        // --- (MỚI) XỬ LÝ VA CHẠM VỚI TAG "SCORE" ---
        if (other.CompareTag("Score"))
        {
            if (GameManager.Instance != null)
            {
                // Gọi hàm AddScore trong GameManager
                GameManager.Instance.AddScore(scorePickupAmount);
            }

            // --- 🚀 AUDIO MỚI KHI ĂN ĐIỂM ---
            if (am != null)
            {
                am.PlaySFX(am.score);
            }
            // -------------------------------

            // Hủy đối tượng "Score" sau khi va chạm
            Destroy(other.gameObject);
        }
        // ---------------------------------------------
    }
}