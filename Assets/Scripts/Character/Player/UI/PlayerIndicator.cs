using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// プレイヤーの体力（正気度）を表示するUI
/// </summary>
public class PlayerIndicator : MonoBehaviour
{
    [SerializeField] Slider healthSlider;
    [SerializeField] TextMeshProUGUI healthText;

    [SerializeField] float updateSpeed = 1f;

    private float displayedHealth;
    private float currentHealth;
    private Coroutine cor_animation;

    float maxHealth;



    public void Initialize(float health)
    {
        displayedHealth = health;
        maxHealth = health;
        healthSlider.value = healthSlider.maxValue;
        SetText(health);
    }

    public void UpdateHealth(float health)
    {
        currentHealth = health;

        // 実行中のアニメーションを中断
        if (cor_animation != null)
        {
            StopCoroutine(cor_animation);
            cor_animation = null;
        }

        // 現在の表示値から新しいアニメーションを開始
        cor_animation = StartCoroutine(Animation());
    }

    // 途中で体力が変わった場合に対応する
    IEnumerator Animation()
    {
        float elapsed = 0f;

        // アニメーション開始時点の表示値を保存
        float startHealth = displayedHealth;
        float targetHealth = currentHealth;

        while (elapsed < updateSpeed)
        {
            elapsed += Time.deltaTime;

            // イージング
            float t = Easing.EaseOutQuad(
                Mathf.Clamp01(elapsed / updateSpeed)
            );

            displayedHealth = Mathf.Lerp(startHealth, targetHealth, t);

            healthSlider.value = displayedHealth / maxHealth;
            SetText(displayedHealth);

            yield return null;
        }

        // 最終値を確実に反映
        displayedHealth = targetHealth;
        displayedHealth = targetHealth;

        healthSlider.value = displayedHealth / maxHealth;
        SetText(displayedHealth);

        cor_animation = null;
    }

    void SetText(float health)
    {
        if (health < 0) health = 0;
        healthText.text = health.ToString("F0") + "/" + maxHealth.ToString("F0");
    }
}