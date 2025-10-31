using UnityEngine;

public class AudioManagement : MonoBehaviour
{
    public static AudioManagement Instance;

    public AudioSource nhacNen; // AudioSource cho nhạc nền
    public AudioSource nhacHieuUng; // AudioSource cho hiệu ứng (SFX)

    // --- Danh sách AudioClip ---
    // Bạn vẫn cần kéo các file âm thanh vào đây trong Inspector
    // để các script khác có thể truy cập chúng
    public AudioClip score;
    public AudioClip asteroidDestroy;
    public AudioClip amThanhDan;
    public AudioClip button;
    public AudioClip gameOver;
    public AudioClip music;
    public AudioClip buff;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Tùy chọn: Giữ cho AudioManagement tồn tại giữa các scene
            // DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Tự động phát nhạc nền khi game bắt đầu
        PlayMusic();
    }

    // --- Hàm cho Nhạc Nền ---

    public void PlayMusic()
    {
        if (nhacNen.clip != music)
        {
            nhacNen.clip = music;
        }

        if (!nhacNen.isPlaying)
        {
            nhacNen.loop = true;
            nhacNen.Play();
        }
    }

    public void StopMusic()
    {
        nhacNen.Stop();
    }

    // --- HÀM PLAYONESHO T DÙNG CHUNG CHO SFX ---

    /// <summary>
    /// Phát một hiệu ứng âm thanh (SFX) một lần trên AudioSource 'nhacHieuUng'.
    /// </summary>
    /// <param name="clipToPlay">AudioClip (file âm thanh) bạn muốn phát.</param>
    public void PlaySFX(AudioClip clipToPlay)
    {
        if (clipToPlay != null)
        {
            nhacHieuUng.PlayOneShot(clipToPlay);
        }
        else
        {
            Debug.LogWarning("PlaySFX: Bạn đã cố gắng phát một AudioClip bị null!");
        }
    }
}