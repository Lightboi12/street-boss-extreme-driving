using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance { get; private set; }

    public WaypointPath path;
    public int laps = 3;
    public RacerProgress Player;
    public List<RacerProgress> racers = new List<RacerProgress>();   // include the player
    public int[] coinRewards = { 300, 200, 120, 60, 30 };
    public float startDelay = 1f;

    public bool Started { get; private set; }
    public bool PlayerFinished { get; private set; }
    public float RaceTime => Started ? Time.time - startTime : 0f;
    public int PlayerReward { get; private set; }

    public event Action<int> OnCountdown;           // 3, 2, 1, 0 (= GO)
    public event Action<int, float, int> OnPlayerFinished;  // place, time, coins

    float startTime;
    readonly List<RacerProgress> finishOrder = new List<RacerProgress>();

    void Awake() { Instance = this; }

    IEnumerator Start()
    {
        path.Rebuild();
        foreach (var r in racers)
        {
            r.Init(path, laps); r.Car.locked = true;
            r.OnFinished += HandleFinished;
        }
        yield return new WaitForSeconds(startDelay);
        for (int i = 3; i > 0; i--) { OnCountdown?.Invoke(i); yield return new WaitForSeconds(1f); }
        OnCountdown?.Invoke(0);
        startTime = Time.time; Started = true;
        foreach (var r in racers) { r.Car.locked = false; r.BeginRace(); }
    }

    void HandleFinished(RacerProgress r)
    {
        finishOrder.Add(r);
        if (r != Player || PlayerFinished) return;
        PlayerFinished = true;
        int place = finishOrder.IndexOf(r) + 1;
        PlayerReward = place <= coinRewards.Length ? coinRewards[place - 1] : 10;
        SaveSystem.AddCoins(PlayerReward);
        OnPlayerFinished?.Invoke(place, r.FinishTime, PlayerReward);
    }

    /// 1-based race position of a racer right now.
    public int GetPosition(RacerProgress r)
    {
        int fi = finishOrder.IndexOf(r);
        if (fi >= 0) return fi + 1;
        int pos = finishOrder.Count + 1;
        foreach (var o in racers)
            if (o != r && !o.Finished && o.Progress > r.Progress) pos++;
        return pos;
    }

    void OnDestroy() { if (Instance == this) Instance = null; }
}
