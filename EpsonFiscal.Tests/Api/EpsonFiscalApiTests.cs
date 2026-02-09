using EpsonFiscal.Epos;
using System;
using System.Xml.Linq;
using Xunit;

namespace EpsonFiscal.Tests.Api;

public class EpsonFiscalApiTests
{
    // -------------------------
    // <printerCommand>
    // -------------------------

    [Fact]
    public void PrinterCommand_DisplayText_ShouldBuildExpectedXml_WithPrefix00()
    {
        var actual = EpsonFiscalApi.PrinterCommand.DisplayText(operatorId: 1, text: "HELLO");

        var expected =
            @"<printerCommand>
                <displayText operator=""1"" data=""00 HELLO"" />
              </printerCommand>";

        AssertXmlEqual(expected, actual);
    }

    [Fact]
    public void PrinterCommand_DisplayText_ShouldNotDoublePrefix00()
    {
        var actual = EpsonFiscalApi.PrinterCommand.DisplayText(operatorId: 1, text: "00 ALREADY");

        var expected =
            @"<printerCommand>
                <displayText operator=""1"" data=""00 ALREADY"" />
              </printerCommand>";

        AssertXmlEqual(expected, actual);
    }

    [Fact]
    public void PrinterCommand_OpenDrawer_ShouldBuildExpectedXml()
    {
        var actual = EpsonFiscalApi.PrinterCommand.OpenDrawer(operatorId: 2);

        var expected =
            @"<printerCommand>
                <openDrawer operator=""2"" />
              </printerCommand>";

        AssertXmlEqual(expected, actual);
    }

    [Fact]
    public void PrinterCommand_ClearText_ShouldBuildExpectedXml()
    {
        var actual = EpsonFiscalApi.PrinterCommand.ClearText(operatorId: 3);

        var expected =
            @"<printerCommand>
                <clearText operator=""3"" />
              </printerCommand>";

        AssertXmlEqual(expected, actual);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void PrinterCommand_InvalidOperator_ShouldThrow(int operatorId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EpsonFiscalApi.PrinterCommand.DisplayText(operatorId, "X"));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EpsonFiscalApi.PrinterCommand.OpenDrawer(operatorId));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EpsonFiscalApi.PrinterCommand.ClearText(operatorId));
    }

    [Fact]
    public void PrinterCommand_NullText_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(() =>
            EpsonFiscalApi.PrinterCommand.DisplayText(1, null!));
    }

    // -------------------------
    // <printerFiscalReport>
    // -------------------------


    [Fact]
    public void ZReport_ShouldBuildExpectedXml_WithOptionalDisplayText()
    {
        var actual = EpsonFiscalApi.ZReport(operatorId: 1, timeoutSeconds: 30, displayText: "Message on customer display");

        var expected =
            @"<printerFiscalReport>
            <displayText operator=""1"" data=""Message on customer display"" />
            <printZReport operator=""1"" timeout=""30"" />
          </printerFiscalReport>";

        AssertXmlEqual(expected, actual);
    }

    [Fact]
    public void ZReport_ShouldBuildExpectedXml_WithoutDisplayText()
    {
        var actual = EpsonFiscalApi.ZReport(operatorId: 1, timeoutSeconds: 30);

        var expected =
            @"<printerFiscalReport>
            <printZReport operator=""1"" timeout=""30"" />
          </printerFiscalReport>";

        AssertXmlEqual(expected, actual);
    }

    // -------------------------
    // DirectIO
    // -------------------------

    [Fact]
    public void DirectIo_AutoVoid1078_ShouldBuildExpectedXml()
    {
        var actual = EpsonFiscalApi.DirectIo.AutoVoid1078(operatorId: 7);

        // Timeout is defaulted by EposDirectIoBuilder.Build(...) to 10000ms.
        var expected =
            @"<printerCommand>
                <directIO command=""1078"" data=""7"" timeout=""10000"" />
              </printerCommand>";

        AssertXmlEqual(expected, actual);
    }

    // -------------------------
    // XML helpers
    // -------------------------

    private static void AssertXmlEqual(string expectedXmlFragment, string actualSoapXml)
    {
        var expectedRoot = XDocument.Parse(expectedXmlFragment).Root
            ?? throw new InvalidOperationException("Expected XML has no root element.");

        var expectedNormalized = expectedRoot.ToString(SaveOptions.DisableFormatting);

        var actualDoc = XDocument.Parse(actualSoapXml);

        var actualRoot = actualDoc
            .Descendants()
            .FirstOrDefault(e => e.Name.LocalName == expectedRoot.Name.LocalName)
            ?? throw new InvalidOperationException($"Actual XML does not contain <{expectedRoot.Name.LocalName}>.");

        var actualNormalized = actualRoot.ToString(SaveOptions.DisableFormatting);

        Assert.Equal(expectedNormalized, actualNormalized);
    }


}
