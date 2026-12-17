using System;

public class Wallet
{
    private const int SessionSeconds = 25 * 60;
    private const int SessionBonus = 15;
    private const int FirstSessionBonus = 30;
    private const int BreakLimitSeconds = 60;
    private const int DailyCapSeconds = 360 * 60;

    private int _sessionSeconds;
    private int _breakSeconds;

    public SaveData Data { get; }

    public Wallet(SaveData data) => Data = data;

    // Call once per second. Returns the bonus gems earned on this tick.
    public int Tick(bool working, DateTime now)
    {
        StartNewDayIfNeeded(now);

        if (!working)
        {
            _breakSeconds++;
            if (_breakSeconds >= BreakLimitSeconds) _sessionSeconds = 0;
            return 0;
        }

        _breakSeconds = 0;
        _sessionSeconds++;
        Data.TodaySeconds++;

        if (Data.TodaySeconds % 60 == 0 && Data.TodaySeconds <= DailyCapSeconds)
            Data.Gems++;

        if (_sessionSeconds < SessionSeconds) return 0;

        _sessionSeconds = 0;
        int bonus = SessionBonus;
        if (!Data.FirstSessionDone)
        {
            bonus += FirstSessionBonus;
            Data.FirstSessionDone = true;
        }
        Data.Gems += bonus;
        return bonus;
    }

    private void StartNewDayIfNeeded(DateTime now)
    {
        string today = now.ToString("yyyy-MM-dd");
        if (Data.Date == today) return;

        Data.Date = today;
        Data.TodaySeconds = 0;
        Data.FirstSessionDone = false;
        _sessionSeconds = 0;
    }
}