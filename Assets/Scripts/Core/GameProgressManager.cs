using System.Collections;
using UnityEngine;

public class GameProgressManager : SceneSingleton<GameProgressManager>
{
    [SerializeField] StageController stage;
    Coroutine cor_Progress;
    protected override void OnSingletonAwake()
    {
    }

    protected override void OnSingletonDestroy()
    {
    }

    void Start()
    {
        if(cor_Progress == null)
            cor_Progress = StartCoroutine(GameProgressing());
    }

    /// <summary>
    /// ゲームの進行を管理する
    /// </summary>
    IEnumerator GameProgressing()
    {
        yield return stage.InBattle();


        cor_Progress = null;
        Debug.Log("<color=red>Game ended</color>");
    }

    public void ResetProgress()
    {
    }
}