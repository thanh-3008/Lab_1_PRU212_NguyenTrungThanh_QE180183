using UnityEngine;
using UnityEngine.UI;

public class UpdateBarHp : MonoBehaviour
{
    public Image HP;
    public void updateBarHp(float currentHp,float maxHp)
    {
        HP.fillAmount = currentHp/maxHp;
    }
}
