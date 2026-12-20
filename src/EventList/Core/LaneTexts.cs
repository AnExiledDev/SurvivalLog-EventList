using ExiledToolkit.Kit;
using ExiledToolkit.Web;

namespace EventList.Core;

/// <summary>The words the Lanes layout writes itself: lane names, hints, times and needs. lanes.js reads them by name.</summary>
public static class LaneTexts
{
    public static readonly Phrase Now = new("Now", "紧急");
    public static readonly Phrase Countdowns = new("Countdowns", "倒计时");
    public static readonly Phrase InProgress = new("In progress", "进行中");
    public static readonly Phrase EverythingElse = new("Everything else", "其他");
    public static readonly Phrase Story = new("{0} story", "主线 {0}");
    public static readonly Phrase Next = new("next {0}", "下一个 {0}");
    public static readonly Phrase Crisis = new("now", "现在");
    public static readonly Phrase RunsOut = new("runs out {0}", "{0} 到期");
    public static readonly Phrase Need = new("need {0}, have {1}", "需要 {0}，已有 {1}");
    public static readonly Phrase Today = new("today {0}", "今天 {0}");
    public static readonly Phrase Tomorrow = new("tomorrow {0}", "明天 {0}");
    public static readonly Phrase OnDay = new("day {0} {1}", "第{0}天 {1}");
    public static readonly Phrase DaysLater = new("+{0}d {1}", "+{0}天 {1}");
    public static readonly Phrase Minutes = new("{0}m", "{0}分");
    public static readonly Phrase Hours = new("{0}h", "{0}小时");
    public static readonly Phrase HoursMinutes = new("{0}h {1}m", "{0}小时{1}分");
    public static readonly Phrase Days = new("{0}d", "{0}天");
    public static readonly Phrase DaysHours = new("{0}d {1}h", "{0}天{1}小时");

    /// <summary>The words as lanes.js reads them. They go inside the call that finds the frame, so <c>w</c> is the CoreUI1 window.</summary>
    public static readonly PageWords Words = new("w.__sleventlistWords", new[]
    {
        ("now", Now), ("timed", Countdowns), ("progress", InProgress), ("rest", EverythingElse),
        ("story", Story), ("next", Next), ("crisis", Crisis), ("runsOut", RunsOut), ("need", Need),
        ("today", Today), ("tomorrow", Tomorrow), ("day", OnDay), ("later", DaysLater),
        ("minutes", Minutes), ("hours", Hours), ("hoursMinutes", HoursMinutes), ("days", Days), ("daysHours", DaysHours)
    });
}
