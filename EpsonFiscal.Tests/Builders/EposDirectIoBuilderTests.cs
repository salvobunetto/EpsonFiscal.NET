using EpsonFiscal.Epos;
using Xunit;

namespace EpsonFiscal.Tests.Builders;

public class EposDirectIoBuilderTests
{
    [Fact]
    public void DirectIo_Generic_ShouldBuild_PrinterCommand()
    {
        var xml = EpsonFiscalApi.DirectIo.Raw(3217, "01", timeoutMs: 5000);

        Assert.Contains("printerCommand", xml);
        Assert.Contains("directIO", xml);
        Assert.Contains("command=\"3217\"", xml);
        Assert.Contains("data=\"01\"", xml);
        Assert.Contains("timeout=\"5000\"", xml);
    }
}
