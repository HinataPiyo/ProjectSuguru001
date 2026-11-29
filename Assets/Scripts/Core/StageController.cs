using System.Collections;
using UnityEngine;

/// <summary>
/// ステージ管理
/// タイピングミスったら 敵→プレイヤー 攻撃
/// タイピングに成功したら プレイヤー→敵 攻撃
/// </summary>
public class StageController : MonoBehaviour
{
    [SerializeField] QuestionController ctrl_Question;

    [Header("キャラクター(原則1対1)")]
    [SerializeField] EnemyController enemy;
    [SerializeField] PlayerController player;

    WaitUntil waitCharacterAlive;

    public enum BattleState
    {
        Initialize,
        InBattle
    }

    public BattleState State { get; private set; } = BattleState.Initialize;

    void Start()
    {
        // キャラが死ぬまで待つ
        waitCharacterAlive = new WaitUntil(() => !player.IsAlive() || !enemy.IsAlive());
    }

    public IEnumerator InBattle()
    {
        yield return SentenceDataConvert.LoadCSV();     // CSVの読み込みが完了するまで待機
        StartCoroutine(ctrl_Question.ShowQuestions());  // 問題文の生成が完了したら表示
        ctrl_Question.Show();

        State = BattleState.InBattle;
        yield return waitCharacterAlive;

        Debug.Log("<color=green>Battle ended</color>" + (player.IsAlive() ? " Player alive" : ""));
    }

    /// <summary>
    /// タイピングが成功したときの処理
    /// </summary>
    public void TypingSuccess()
    {
        player.Attack(enemy);
    }

    /// <summary>
    /// タイピングが失敗したときの処理
    /// </summary>
    public void TypingFail()
    {
        enemy.Attack(player);
    }
}