using UnityEngine;
using UnityEngine.UI;

/// Timed drift challenge. Coins = banked score / 100.
public class DriftModeManager : MonoBehaviour
{
    public DriftScorer scorer;
    public float duration = 120f;
    public Text timerText, scoreText, comboText, resultText;
    public GameObject resultPanel;

    float left; bool over;

    void Start() { left = duration; if (resultPanel) resultPanel.SetActive(false); }

    void Update()
    {
        if (over) return;
        left -= Time.deltaTime;
        timerText.text = Mathf.CeilToInt(Mathf.Max(0, left)) + "s";
        scoreText.text = Mathf.RoundToInt(scorer.TotalScore).ToString();
        comboText.text = scorer.CurrentScore > 0 ? $"{Mathf.RoundToInt(scorer.CurrentScore)}  x{scorer.Multiplier:0.0}" : "";
        if (left <= 0f) Finish();
    }

    void Finish()
    {
        over = true;
        int coins = Mathf.RoundToInt(scorer.TotalScore / 100f);
        SaveSystem.AddCoins(coins);
        if (resultPanel) resultPanel.SetActive(true);
        if (resultText) resultText.text = $"Score {Mathf.RoundToInt(scorer.TotalScore)}\n+{coins} coins";
    }
}
