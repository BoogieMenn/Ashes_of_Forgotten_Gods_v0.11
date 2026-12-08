using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    [Header("UI Ссылки")]
    public Image hpFill;
    public Image staminaFill;

    [Header("Настройки")]
    public float maxHP = 100f;
    public float currentHP = 100f;

    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float staminaRegenRate = 15f; // Восстановление в секунду

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        // Восстанавливаем выносливость со временем
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            if (currentStamina > maxStamina) currentStamina = maxStamina;
            UpdateUI();
        }
    }

    // Метод для получения урона (вызовем его позже из скрипта паука)
    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
        UpdateUI();
        Debug.Log("Игрок получил урон! HP: " + currentHP);
    }

    // Метод для траты выносливости (например, при спринте)
    public void UseStamina(float amount)
    {
        currentStamina -= amount;
        if (currentStamina < 0) currentStamina = 0;
        UpdateUI();
    }

    // Обновление визуала полосок
    void UpdateUI()
    {
        if (hpFill != null)
            hpFill.fillAmount = currentHP / maxHP;

        if (staminaFill != null)
            staminaFill.fillAmount = currentStamina / maxStamina;
    }
}