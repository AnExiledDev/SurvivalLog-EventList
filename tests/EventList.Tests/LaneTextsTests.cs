using System.Text.RegularExpressions;
using EventList.Core;
using Xunit;

namespace EventList.Tests;

/// <summary>lanes.js writes only the words the plugin sends, so all of them can be translated in one place.</summary>
public class LaneTextsTests
{
    /// <summary>The lane names lanes.js reads as words[key], one per lane.</summary>
    private static readonly string[] LaneNames = { "now", "timed", "progress", "rest" };

    [Fact]
    public void Every_word_the_lanes_read_is_sent_and_every_sent_word_is_read()
    {
        var read = Regex.Matches(Script("EventList.lanes.js"), @"\bwords\.(\w+)").Select(match => match.Groups[1].Value).Concat(LaneNames).Distinct().OrderBy(name => name);
        var sent = LaneTexts.Words.Named.Select(line => line.Name).OrderBy(name => name);

        Assert.Equal(sent, read);
    }

    [Theory]
    [InlineData("EventList.lanes.js")]
    [InlineData("EventList.eventlist.js")]
    public void The_page_scripts_carry_no_Chinese_of_their_own(string name)
    {
        Assert.DoesNotMatch(new Regex(@"[\u3000-\u9fff\uff00-\uffef]"), Script(name));
    }

    private static string Script(string name)
    {
        using var stream = typeof(LaneTextsTests).Assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException(name + " is not embedded in the test assembly");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
