using System.Diagnostics;
using NUnit.Framework;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration.Probing;

/// Samples a probe until it is satisfied or the timeout expires. Use for system integration tests,
/// where modules talk asynchronously: <c>await Poller.AssertEventuallyAsync(probe, TimeSpan.FromSeconds(10));</c>.
public static class Poller
{
    private static readonly TimeSpan PollDelay = TimeSpan.FromMilliseconds(250);

    public static async Task AssertEventuallyAsync(IProbe probe, TimeSpan timeout)
    {
        var stopwatch = Stopwatch.StartNew();

        await probe.SampleAsync();
        while (!probe.IsSatisfied())
        {
            if (stopwatch.Elapsed > timeout)
            {
                Assert.Fail(probe.DescribeFailure());
            }

            await Task.Delay(PollDelay);
            await probe.SampleAsync();
        }
    }
}
