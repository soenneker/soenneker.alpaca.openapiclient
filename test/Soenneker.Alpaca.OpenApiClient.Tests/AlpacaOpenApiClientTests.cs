using Soenneker.Tests.HostedUnit;

namespace Soenneker.Alpaca.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class AlpacaOpenApiClientTests : HostedUnitTest
{
    public AlpacaOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
