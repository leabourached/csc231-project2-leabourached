using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    public ForestHeart heart;
    public Slider healthBar;
    public GameObject bossHUD;

    private bool fightStarted;

    void Start()
    {
        bossHUD.SetActive(false);
    }

    void Update()
    {
        if (heart == null || healthBar == null)
            return;

        if (heart.Vulnerable)
            fightStarted = true;

        bossHUD.SetActive(fightStarted);

        healthBar.maxValue = heart.maxHP;
        healthBar.value = heart.CurrentHP;
    }

    public void HideBar()
    {
        enabled = false;
        bossHUD.SetActive(false);
    }
}