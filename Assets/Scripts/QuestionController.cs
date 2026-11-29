using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class QuestionController : MonoBehaviour
{
    [Header("問題リスト")]
    public List<SentenceDataConvert.Entry> Questions => SentenceDataConvert.Questions;

    // Getter
    public bool IsCompleted => isCompleted;
    public string CurrentSentence => currentSentence;
    public string CurrentRuby => currentRuby;
    public event System.Action<string> OnQuestionChanged;

    // 内部状態
    bool isCompleted = false;
    UIDocument uiDoc;

    VisualElement panel;
    Label sentenceText;
    Label romanizedSentenceText;

    // 現在の問題文とルビ
    string currentSentence = "こんにちはタイピングゲームへ";
    string currentRuby = "こんにちはたいぴんぐげーむへ";

    static readonly int MaxQuestionCount = 5;   // 最大問題数
    int currentQuestionCount = 0;       // 現在の問題番号
    HashSet<string> usedQuestions = new HashSet<string>();      // 使用済み問題

    void Awake()
    {
        uiDoc = GetComponent<UIDocument>();
        var r = uiDoc.rootVisualElement;
        sentenceText = r.Q<Label>("sentence-text-value");
        romanizedSentenceText = r.Q<Label>("romanized-sentence-text-value");
        panel = r.Q<VisualElement>("TypingDisplayView");

        Hide();
    }

    public void CompleteQuestion()
    {
        isCompleted = true;
        Debug.Log("Question completed!");
    }

    // ローマ字表記の表示を更新するメソッド
    public void SetRomanizedSentenceText(string text) => romanizedSentenceText.text = text;

    void Start()
    {
        Show();
        StartCoroutine(Looping());
    }

    IEnumerator Looping()
    {
        yield return SentenceDataConvert.LoadCSV();     // CSVの読み込みが完了するまで待機

        for (int i = 0; i < MaxQuestionCount; i++)
        {
            currentQuestionCount++;
            isCompleted = false;

            // 未使用の問題だけを候補にして選ぶ
            List<SentenceDataConvert.Entry> available = new List<SentenceDataConvert.Entry>();
            foreach (var q in Questions)
            {
                if (!usedQuestions.Contains(q.sentence))
                {
                    available.Add(q);
                }
            }

            if (available.Count == 0)
            {
                yield break;
            }

            int randomIndex = Random.Range(0, available.Count);
            SentenceDataConvert.Entry question = available[randomIndex];
            usedQuestions.Add(question.sentence);

            currentSentence = question.sentence;
            currentRuby = question.ruby;

            // 問題文とひらがな表記を表示
            sentenceText.text = currentSentence;
            romanizedSentenceText.text = currentRuby;
            OnQuestionChanged?.Invoke(currentRuby);

            // 入力が完了するまで待機
            while (!isCompleted)
            {
                yield return null;
            }

            // 入力が完了したら次の問題へ

            // 最大問題数に達したらループを終了
            if(currentQuestionCount >= MaxQuestionCount)
            {
                Hide();
                Debug.Log("All questions completed!");
                break;
            }
        }
    }

    void Show()
    {
        Reset();
        panel.style.display = DisplayStyle.Flex;
    }

    void Hide()
    {
        panel.style.display = DisplayStyle.None;
        Reset();
    }

    void Reset()
    {
        sentenceText.text = "";
        romanizedSentenceText.text = "";
        currentSentence = "";
        currentRuby = "";
        currentQuestionCount = 0;
        usedQuestions.Clear();
    }
}