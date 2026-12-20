using UnityEngine;
using UnityEngine.UI;

public class RaceUI : MonoBehaviour
{
    public RaceManager race;
    public Text positionText, lapText, timeText, countdownText, speedText;
    public GameObject resultPanel; public Text resultText;

    void Start()
    {
        if (resultPanel) resultPanel.SetActive(false);
        race.OnCountdown += n =>
        {
            countdownText.gameObject.SetActive(true);
            countdownText.text = n > 0 ? n.ToString() : "GO!";
            if (n == 0) Invoke(nameof(HideCountdown), 0.8f);
        };
        race.OnPlayerFinished += (place, time, coins) =>
        {
            if (!resultPanel) return;
            resultPanel.SetActive(true);
            resultText.text = $"{Ordinal(place)} place\n{time:0.0}s\n+{coins} coins";
        };
    }

    void HideCountdown() { countdownText.gameObject.SetActive(false); }

    void Update()
    {
        var p = race.Player; if (!p) return;
        positionText.text = race.GetPosition(p) + " / " + race.racers.Count;
        lapText.text = "Lap " + Mathf.Min(p.Lap + 1, race.laps) + " / " + race.laps;
        timeText.text = race.RaceTime.ToString("0.0") + "s";
        if (speedText) speedText.text = Mathf.RoundToInt(p.Car.SpeedKmh) + " km/h";
    }

    static string Ordinal(int n) => n + (n % 100 >= 11 && n % 100 <= 13 ? "th" : (n % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" });
}
