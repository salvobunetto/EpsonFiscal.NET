using EpsonFiscal.Epos;
using EpsonFiscal.Epos.Models;
using Xunit;

namespace EpsonFiscal.Tests;

public class EpsonFiscalTests
{
    [Fact]
    public void Sale_ShouldReturn_FiscalReceiptBuilder()
    {
        var xml = EpsonFiscalApi.Sale()
            .AddItem("TEST", 1.00m)
            .AddCashPayment(1.00m, index: 0)
            .End();

        Assert.Contains("printerFiscalReceipt", xml);
        Assert.Contains("beginFiscalReceipt", xml);
        Assert.Contains("printRecItem", xml);
        Assert.Contains("printRecTotal", xml);
        Assert.Contains("endFiscalReceipt", xml);
    }

    [Fact]
    public void Refund_ShouldBuild_Type4Message_CompactPreferred()
    {
        var r = new ReferencedFiscalDocument(
            ZReportNumber: 279,
            DocumentNumber: 10,
            Date: new DateOnly(2019, 3, 8),
            FiscalSerialNumber: "99MEY123456");

        var xml = EpsonFiscalApi.Refund(r, operatorId: 1, format: ReferenceMessageFormat.CompactPreferred)
            .AddItem("ITEM", 5.00m)
            .AddCashPayment(5.00m)
            .End();

        Assert.Contains("printerFiscalReceipt", xml);
        Assert.Contains("printRecMessage", xml);
        Assert.Contains("messageType=\"4\"", xml);
        Assert.Contains("message=\"REFUND 0279 0010 08032019 99MEY123456\"", xml);
    }

    [Fact]
    public void Refund_ShouldBuild_Type4Message_HumanReadable()
    {
        var r = new ReferencedFiscalDocument(
            ZReportNumber: 279,
            DocumentNumber: 10,
            Date: new DateOnly(2019, 3, 8),
            FiscalSerialNumber: "99MEY123456");

        var xml = EpsonFiscalApi.Refund(r, operatorId: 1, format: ReferenceMessageFormat.HumanReadable)
            .End();

        Assert.Contains("messageType=\"4\"", xml);
        Assert.Contains("RESO MERCE N.0279-0010 del 08-03-2019", xml);
    }

    [Fact]
    public void VoidManual_ShouldBuild_Type4Message_CompactPreferred()
    {
        var r = new ReferencedFiscalDocument(
            ZReportNumber: 279,
            DocumentNumber: 10,
            Date: new DateOnly(2019, 3, 8),
            FiscalSerialNumber: "99MEY123456");

        var xml = EpsonFiscalApi.VoidManual(r, operatorId: 1, format: ReferenceMessageFormat.CompactPreferred)
            .End();

        Assert.Contains("printerFiscalReceipt", xml);
        Assert.Contains("printRecMessage", xml);
        Assert.Contains("messageType=\"4\"", xml);
        Assert.Contains("message=\"VOID 0279 0010 08032019 99MEY123456\"", xml);
    }

    [Fact]
    public void VoidManual_ShouldBuild_Type4Message_HumanReadable()
    {
        var r = new ReferencedFiscalDocument(
            ZReportNumber: 279,
            DocumentNumber: 10,
            Date: new DateOnly(2019, 3, 8),
            FiscalSerialNumber: "99MEY123456");

        var xml = EpsonFiscalApi.VoidManual(r, operatorId: 1, format: ReferenceMessageFormat.HumanReadable)
            .End();

        Assert.Contains("messageType=\"4\"", xml);
        Assert.Contains("ANNULLAMENTO N.0279-0010 del 08-03-2019", xml);
    }

    [Fact]
    public void DirectIo_Generic_ShouldBuild_PrinterCommand()
    {
        var xml = EpsonFiscalApi.DirectIo(3217, "01", timeoutMs: 5000);

        Assert.Contains("printerCommand", xml);
        Assert.Contains("directIO", xml);
        Assert.Contains("command=\"3217\"", xml);
        Assert.Contains("data=\"01\"", xml);
        Assert.Contains("timeout=\"5000\"", xml);
    }

    [Fact]
    public void VoidAuto1078_ShouldBuild_PrinterCommand_WithExpectedDataAndTimeout()
    {
        var r = new ReferencedFiscalDocument(
            ZReportNumber: 279,
            DocumentNumber: 10,
            Date: new DateOnly(2019, 3, 8),
            FiscalSerialNumber: "99MEY123456");

        var xml = EpsonFiscalApi.VoidAuto1078(r, operatorId: 1, timeoutMs: 10000, format: ReferenceMessageFormat.CompactPreferred);

        Assert.Contains("printerCommand", xml);
        Assert.Contains("directIO", xml);
        Assert.Contains("command=\"1078\"", xml);
        Assert.Contains("timeout=\"10000\"", xml);

        // Prefisso + VOID ... (come nel tuo snippet)
        Assert.Contains("data=\"0140001VOID 0279 0010 08032019 99MEY123456\"", xml);
    }
}
