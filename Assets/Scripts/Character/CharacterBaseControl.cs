using UnityEngine;

public class CharacterBaseControl : MonoBehaviour
{
    [SerializeField] float health = 100;
    [SerializeField] float attack = 10;

    public bool IsAlive() => health > 0;

    /// <summary>
    /// ダメージを受ける処理
    /// </summary>
    /// <param name="amount">ダメージ量</param>
    /// <returns>死亡したか</returns>
    public virtual bool TakeDamage(float amount)
    {
        health -= amount;

        Debug.Log($"<color=yellow>({name})Take Damage:</color> {amount} health:{health}");
        if(health <= 0)
        {
            Die();
            return true;
        }
        
        return false;
    }
    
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