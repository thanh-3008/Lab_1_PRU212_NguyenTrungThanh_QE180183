using UnityEngine;
using UnityEngine.UI; // Cần cho UI
using TMPro; // Cần cho TextMeshPro
using UnityEngine.SceneManagement; // (MỚI) Cần để restart game

public class GameManager : MonoBehaviour
{
    // --- Singleton Pattern ---
    public static GameManager Instance { get; private set; }
    // -------------------------

    [Header("UI In-Game")]
    [Tooltip("Kéo Text (TextMeshPro) hiển thị điểm vào đây")]
    public TextMeshProUGUI scoreText;
    [Tooltip("Kéo Text (TextMeshPro) hiển thị quãng đường vào đây")]
    public TextMeshProUGUI distanceText;

    [Header("UI Game Over")]
    [Tooltip("Kéo Panel Game Over (đang bị ẩn) vào đây")]
    public GameObject gameOverPanel;
    [Tooltip("Kéo Text (TextMeshPro) hiển thị điểm cuối cùng")]
    public TextMeshProUGUI finalScoreText;
    [Tooltip("Kéo Text (TextMeshPro) hiển thị điểm cao nhất")]
    public TextMeshProUGUI highScoreText;
    // --- (MỚI) THÊM TEXT CHO QUÃNG ĐƯỜNG CUỐI CÙNG ---
    [Tooltip("Kéo Text (TextMeshPro) hiển thị quãng đường cuối cùng")]
    public TextMeshProUGUI finalDistanceText;
    // --------------------------------------------------

    [Header("Dependencies")]
    [Tooltip("Kéo GameObject của Player (chứa SpaceShipController) vào đây")]
    public SpaceShipController playerController;

    [Header("Distance Tracking")]
    [Tooltip("Tốc độ quãng đường tăng mỗi giây (cơ bản)")]
    public float baseDistancePerSecond = 20f;
    [Tooltip("Hệ số nhân khi nhấn Shift (boost)")]
    public float distanceBoostMultiplier = 5f; // x5 theo yêu cầu
    private float currentDistance;


    // Biến nội bộ
    private int currentScore;
    private const string HIGH_SCORE_KEY = "HighScore";

    void Awake()
    {
        // --- Cài đặt Singleton ---
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
        // -------------------------
    }

    void Start()
    {
        // Ẩn panel Game Over khi bắt đầu
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // Reset điểm khi bắt đầu game
        currentScore = 0;
        UpdateScoreText();

        // (MỚI) Reset quãng đường khi bắt đầu game
        currentDistance = 0f;
        UpdateDistanceText();

        // (MỚI) Kiểm tra tham chiếu Player
        if (playerController == null)
        {
            Debug.LogError("CHƯA GÁN 'playerController' CHO GAME MANAGER!", this.gameObject);
        }

        // Đảm bảo game đang chạy
        Time.timeScale = 1f;
    }

    void Update()
    {
        // Chỉ tính quãng đường nếu game đang chạy (chưa Game Over)
        if (Time.timeScale > 0 && playerController != null && playerController.gameObject.activeSelf)
        {
            // Xác định hệ số nhân
            float currentMultiplier = 1f;
            if (playerController.IsBoosting)
            {
                currentMultiplier = distanceBoostMultiplier; // x5
            }

            // Tăng quãng đường dựa trên thời gian
            currentDistance += baseDistancePerSecond * currentMultiplier * Time.deltaTime;
            UpdateDistanceText();
        }
    }


    // Hàm này được gọi bởi AsteroidController khi thiên thạch bị phá hủy
    // (HOẶC bởi SpaceShipController khi va chạm "Score")
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreText();
    }

    // Cập nhật text điểm số
    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "" + currentScore;
        }
    }

    // (MỚI) Hàm cập nhật text quãng đường
    private void UpdateDistanceText()
    {
        if (distanceText != null)
        {
            // Làm tròn xuống để hiển thị số nguyên
            distanceText.text = Mathf.FloorToInt(currentDistance) + "m";
        }
    }


    // Hàm này được gọi bởi SpaceShipController khi tàu chết
    public void ShowGameOver()
    {
        // Dừng game
        Time.timeScale = 0f;

        // Hiển thị panel Game Over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Lấy High Score cũ đã lưu
        int oldHighScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);

        // Kiểm tra điểm mới
        if (currentScore > oldHighScore)
        {
            // Lưu High Score mới
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, currentScore);
            oldHighScore = currentScore; // Cập nhật để hiển thị
        }

        // Cập nhật Text trên panel
        if (finalScoreText != null)
        {
            finalScoreText.text = "Your Score: " + currentScore;
        }
        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + oldHighScore;
        }

        // --- (MỚI) CẬP NHẬT QUÃNG ĐƯỜNG CUỐI CÙNG ---
        if (finalDistanceText != null)
        {
            // Lấy giá trị quãng đường đã đi được và hiển thị
            finalDistanceText.text = "Distance: " + Mathf.FloorToInt(currentDistance) + "m";
        }
        // ---------------------------------------------
    }

    // (MỚI - TÙY CHỌN) Thêm các hàm để gọi từ Button UI
    public void RestartGame()
    {
        // Tải lại Scene hiện tại
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        // (Giả sử Scene Menu của bạn có build index là 0)
        SceneManager.LoadScene(0);
    }
}
