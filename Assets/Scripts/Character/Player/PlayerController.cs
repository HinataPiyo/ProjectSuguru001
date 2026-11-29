using UnityEngine;

public class PlayerController : CharacterBaseControl
{
    // プレイヤーの場合、体力＝正気度となる
    [SerializeField] PlayerIndicator indicator;

    void Start()
    {
        indicator.Initialize(health);
    }

    /// <summary>
    /// プレイヤーの体力を更新する
    /// </summary>
    protected override void UpdateHealthUI()
    {
        indicator.UpdateHealth(health);
    }
}