using EpsonFiscal.Epos.Builders;
using EpsonFiscal.Epos.Models;
using Xunit;

namespace EpsonFiscal.Tests.Builders;

public class EposNonFiscalDocumentBuilderTests
{
    [Fact]
    public void NonFiscalBuilder_ShouldGenerate_SoapEnvelopeAndNonFiscalDocument()
    {
        var xml = EposNonFiscalDocumentBuilder
            .Begin()
            .AddText("Hello", FontType.Bold)
            .AddQrCode("https://example.com")
            .End();

        Assert.Contains("Envelope", xml);
        Assert.Contains("Body", xml);
        Assert.Contains("printerNonFiscal", xml);
        Assert.Contains("beginNonFiscal", xml);
        Assert.Contains("printNormal", xml);
        Assert.Contains("printBarCode", xml);
        Assert.Contains("endNonFiscal", xml);
    }

    [Fact]
    public void NonFiscalBuilder_ShouldEscape_Text()
    {
        var xml = EposNonFiscalDocumentBuilder
            .Begin()
            .AddText("A&B")
            .End();

        Assert.Contains("A&amp;B", xml);
    }
}
