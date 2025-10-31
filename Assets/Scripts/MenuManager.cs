using UnityEngine;
using UnityEngine.SceneManagement; // BẮT BUỘC phải có để quản lý scene

/// <summary>
/// Quản lý tất cả các chức năng của Menu và Nút bấm trong game.
/// Gắn script này vào một GameObject (ví dụ: GameManager, Canvas).
/// </summary>
public class MenuManager : MonoBehaviour
{
    [Header("Tên Các Scene")]

    [Header("UI Panels")]
    [Tooltip("Kéo Panel UI của Pause Menu (đang bị ẩn) vào đây")]
    public GameObject pauseMenuPanel; // Panel này sẽ được Bật/Tắt

    [Header("Thiết Lập Pause (MỚI)")]
    [Tooltip("ĐÁNH DẤU (check) vào ô này nếu đây là màn game (để cho phép nhấn ESC)")]
    public bool isPausable = false; // (MỚI)

    // Biến nội bộ để theo dõi trạng thái pause
    private bool isPaused = false;

    // (MỚI) HÀM UPDATE ĐỂ BẮT PHÍM ESC
    void Update()
    {
        // 1. Kiểm tra xem màn này có được phép pause không
        if (!isPausable)
        {
            return; // Nếu không được phép (ví dụ: ở Main Menu), thì không làm gì cả
        }

        // 2. Nếu được phép, kiểm tra xem người chơi có nhấn ESC không
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 3. Nếu đang pause, thì resume
            if (isPaused)
            {
                ResumeGame();
            }
            // 4. Nếu không pause, thì pause
            else
            {
                PauseGame();
            }
        }
    }


    // --- CÁC HÀM CHO NÚT BẤM ---

    // Hàm private để phát âm thanh nút bấm, tránh lặp code
    private void PlayButtonSound()
    {
        if (AudioManagement.Instance != null)
        {
            AudioManagement.Instance.PlaySFX(AudioManagement.Instance.button);
        }
    }

    // Dùng cho nút "Play Game"
    public void PlayGame()
    {
        PlayButtonSound(); // 🚀 AUDIO
        isPaused = false; // (MỚI) Đảm bảo reset trạng thái
        Time.timeScale = 1f;
        SceneManager.LoadScene(2); // Dùng tên scene sẽ an toàn hơn
    }

    // Dùng cho nút "Tutorial"
    public void ShowTutorial()
    {
        PlayButtonSound(); // 🚀 AUDIO
        isPaused = false; // (MỚI)
        Time.timeScale = 1f;
        SceneManager.LoadScene(1); // Dùng tên scene
    }

    // Dùng cho nút "Quit"
    public void QuitGame()
    {
        PlayButtonSound(); // 🚀 AUDIO
        Debug.Log("Đã nhấn nút Quit!");
        Application.Quit();
    }

    // Dùng cho nút "Reset" (ví dụ: chơi lại màn)
    public void ResetGame()
    {
        PlayButtonSound(); // 🚀 AUDIO
        isPaused = false; // (MỚI)
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Dùng cho nút "Back to Menu"
    public void BackToMenu()
    {
        PlayButtonSound(); // 🚀 AUDIO
        isPaused = false; // (MỚI)
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // Dùng tên scene
    }

    // Dùng cho nút "Pause" (nút có icon Tạm Dừng HOẶC BẮT PHÍM ESC)
    public void PauseGame()
    {
        // Chỉ pause nếu màn này được phép
        if (!isPausable) return;

        // Tránh trường hợp đang pause rồi mà vẫn nhấn nút pause
        if (isPaused) return;

        PlayButtonSound(); // 🚀 AUDIO

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }

        Time.timeScale = 0f; // Dừng thời gian
        isPaused = true; // (MỚI) Cập nhật trạng thái
    }

    // Dùng cho nút "Resume" (nút tiếp tục trong Pause Menu)
    public void ResumeGame()
    {
        // Tránh trường hợp đang không pause mà gọi hàm này
        if (!isPaused) return;

        PlayButtonSound(); // 🚀 AUDIO

        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }

        Time.timeScale = 1f; // Cho game chạy lại
        isPaused = false; // (MỚI) Cập nhật trạng thái
    }
}