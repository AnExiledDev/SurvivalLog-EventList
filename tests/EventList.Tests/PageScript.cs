using EventList.Core;
using Jint;

namespace EventList.Tests;

/// <summary>
/// lanes.js and eventlist.js exactly as the plugin embeds them, run in Jint on top of FakePage.js, a page with only the parts of
/// CoreUI1 the script touches. Tests talk to it in JavaScript expressions and read back plain strings, numbers and
/// booleans.
/// </summary>
internal sealed class PageScript
{
    private readonly Engine _engine = new();

    private PageScript(string? pageSpec, bool isInRoot = false)
    {
        _engine.Execute(Resource("EventList.Tests.FakePage.js"));

        if (isInRoot) _engine.Execute(Resource("EventList.Tests.FrameFake.js"));

        if (pageSpec != null) _engine.Execute("var page = buildPage(" + pageSpec + ");");

        _engine.Execute(Resource("EventList.lanes.js"));
        _engine.Execute(Resource("EventList.eventlist.js"));

        Words(false);
    }

    /// <summary>The script with no events list in the page, for the rules it exports.</summary>
    public static PageScript Alone() => new(null);

    /// <summary>The script in a page drawn from a buildPage spec; the page is the global <c>page</c>.</summary>
    public static PageScript On(string pageSpec) => new(pageSpec);

    /// <summary>The same, with the page inside a Root.html whose frames the tests open and close (FrameFake.js).</summary>
    public static PageScript InRoot(string pageSpec) => new(pageSpec, true);

    /// <summary>What the plugin's check call does once it has found the frame.</summary>
    public string Apply(string settings) => Text($"window.__sleventlist.apply({settings})");

    /// <summary>The check call with the event badge, and the phone's document (a JavaScript expression, or "null").</summary>
    public string Apply(string settings, string badge, string phoneDocument) =>
        Text($"window.__sleventlist.apply({settings}, {badge}, {phoneDocument})");

    /// <summary>The check call with the lanes' facts as well (a JavaScript expression).</summary>
    public string Apply(string settings, string badge, string phoneDocument, string facts) =>
        Text($"window.__sleventlist.apply({settings}, {badge}, {phoneDocument}, {facts})");

    /// <summary>The lanes' words as the plugin sends them, inside the frame where <c>w</c> is the page's window. The script starts with the English ones.</summary>
    public void Words(bool isChinese) => Run("var w = window;" + LaneTexts.Words.Script(isChinese));

    public void Run(string statements) => _engine.Execute(statements);

    public string Text(string expression) => _engine.Evaluate($"String({expression})").AsString();

    public bool Is(string expression) => _engine.Evaluate($"!!({expression})").AsBoolean();

    public double Number(string expression) => _engine.Evaluate($"Number({expression})").AsNumber();

    private static string Resource(string name)
    {
        using var stream = typeof(PageScript).Assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException(name + " is not embedded in the test assembly");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
