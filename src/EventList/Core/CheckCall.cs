namespace EventList.Core;

/// <summary>
/// The check call as it was last built. The plugin sends it every couple of seconds and it changes only with the
/// settings, the badge, the lanes' facts or the words it carries, so the same text is handed back until one of them does.
/// </summary>
public sealed class CheckCall
{
    private ListSettings? _settings;
    private PhoneBadge? _badge;
    private string _facts = LaneFacts.None;
    private string _words = "";
    private string _call = "";

    public string For(ListSettings settings, PhoneBadge badge, string facts = LaneFacts.None, string words = "")
    {
        if (settings.Equals(_settings) && badge.Equals(_badge) && string.Equals(facts, _facts, System.StringComparison.Ordinal) && string.Equals(words, _words, System.StringComparison.Ordinal)) return _call;

        _settings = settings;
        _badge = badge;
        _facts = facts;
        _words = words;

        return _call = PageCalls.Check(settings, badge, facts, words);
    }
}
