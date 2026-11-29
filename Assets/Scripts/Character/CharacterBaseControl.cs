using UnityEngine;

public class CharacterBaseControl : MonoBehaviour
{
    [SerializeField] CharacterBaseIndicator indicator;
    [SerializeField] protected float health = 100;
    [SerializeField] float attack = 10;

    public bool IsAlive() => health > 0;

    void Start()
    {
        indicator.Initialize(health);
        Initialize();
    }

    protected virtual void Initialize() { }

    /// <summary>
    /// ダメージを受ける処理
    /// </summary>
    /// <param name="amount">ダメージ量</param>
    /// <returns>死亡したか</returns>
    public virtual bool TakeDamage(float amount)
    {
        health -= amount;
        UpdateHealthUI();

        Debug.Log($"<color=yellow>({name})Take Damage:</color> {amount} health:{health}");
        if(health <= 0)
        {
            Die();
            return true;
        }
        
        return false;
    }

    /// <summary>
    /// 実際の体力の数値が変化した後に呼ばれる処理
    /// </summary>
    protected virtual void UpdateHealthUI() { indicator.UpdateHealth(health); }
    
    protected virtual void Die()
    {
        Debug.Log("Character died");
        Destroy(gameObject);
    }

    public void Attack(CharacterBaseControl target)
    {
        target.TakeDamage(attack);
    }
}