using System.Runtime.CompilerServices;
using Xunit;

namespace Qasimha.Sdk.Tests;

public class FixturesInSyncTests
{
    [SkippableFact]
    public void Local_fixtures_match_the_contract_snapshot()
    {
        var here = TestDirectory();
        var contract = Path.GetFullPath(Path.Combine(here, "..", "..", "..", "..", "contract", "fixtures"));
        Skip.IfNot(Directory.Exists(contract), "Not running inside the integrations tree.");

        var local = Path.Combine(here, "fixtures");
        Assert.Equal(Names(contract), Names(local));
        foreach (var name in Names(contract))
        {
            Assert.True(
                File.ReadAllText(Path.Combine(contract, name)) == File.ReadAllText(Path.Combine(local, name)),
                $"{name} differs from the contract fixture");
        }
    }

    private static string[] Names(string directory) =>
        Directory.GetFiles(directory, "*.json").Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal).ToArray();

    private static string TestDirectory([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
}
