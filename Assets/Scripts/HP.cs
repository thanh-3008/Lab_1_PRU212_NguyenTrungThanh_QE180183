using UnityEngine;
using UnityEngine.UI;

public class HP : MonoBehaviour
{
    [Tooltip("Kéo Image 'Fill' của thanh máu vào đây")]
    public Image HPTau; // Tên biến của bạn

    [Header("Health Colors")]
    [Tooltip("Màu khi máu trên 75%")]
    public Color colorGreen = new Color32(76, 175, 80, 255);

    [Tooltip("Màu khi máu từ 50% - 75%")]
    public Color colorYellow = new Color32(255, 235, 59, 255);

    [Tooltip("Màu khi máu từ 25% - 50%")]
    public Color colorOrange = new Color32(255, 152, 0, 255);

    [Tooltip("Màu khi máu dưới 25%")]
    public Color colorRed = new Color32(244, 67, 54, 255);

    /// <summary>
    /// Hàm này được PlayerController gọi để cập nhật UI
    /// </summary>
    public void CapNhatThanhMau(float currentHeal, float maxHeal)
    {
        if (HPTau == null)
        {
            Debug.LogWarning("Chưa gán Image HPTau cho script HP!");
            return;
        }

        // 1. Tính toán tỉ lệ (0.0 đến 1.0)
        float fillPercent = currentHeal / maxHeal;

        // 2. Cập nhật fill amount
        HPTau.fillAmount = fillPercent;

        // 3. Cập nhật màu sắc (LOGIC MỚI)
        if (fillPercent > 0.75f)
        {
            HPTau.color = colorGreen;
        }
        else if (fillPercent > 0.5f) // (từ 50% - 75%)
        {
            HPTau.color = colorYellow;
        }
        else if (fillPercent > 0.25f) // (từ 25% - 50%)
        {
            HPTau.color = colorOrange;
        }
        else // (dưới 25%)
        {
            HPTau.color = colorRed;
        }
    }
}