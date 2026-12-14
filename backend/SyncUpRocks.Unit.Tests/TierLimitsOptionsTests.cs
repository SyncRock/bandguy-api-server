using SyncUpRocks.Data.Access.Quotas;

namespace SyncUpRocks.Unit.Tests;

public class TierLimitsOptionsTests
{
    private static TierQuotaOptions CreateOptions() => new()
    {
        Setlists = 5,
        Songs = 15,
        ActiveJamSessions = 1,
        ClientsPerJam = 5
    };

    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void SetlistLimitAllowsOnlyCreationBelowCap(int currentCount, bool expected)
    {
        Assert.Equal(expected, CreateOptions().CanCreateSetlist(currentCount));
    }

    [Theory]
    [InlineData(14, 1, true)]
    [InlineData(15, 1, false)]
    [InlineData(14, 2, false)]
    public void SongLimitAccountsForAllSongsBeingCreated(int currentCount, int additionalCount, bool expected)
    {
        Assert.Equal(expected, CreateOptions().CanCreateSongs(currentCount, additionalCount));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void ActiveJamLimitAllowsOnlyOneSession(int currentCount, bool expected)
    {
        Assert.Equal(expected, CreateOptions().CanCreateJamSession(currentCount));
    }

}
