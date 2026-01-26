using EpsonFiscal.Epos;
using Xunit;

namespace EpsonFiscal.Tests;

public class EposResponseParserTests
{
    [Fact]
    public void Parse_ShouldRead_BasicFields()
    {
        var xml =
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
            "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
            "<soapenv:Body>" +
            "<response success=\"true\" code=\"\" status=\"2\">" +
            "<addInfo>" +
            "<lastCommand>74</lastCommand>" +
            "<printerStatus>20110</printerStatus>" +
            "<fiscalReceiptNumber>123</fiscalReceiptNumber>" +
            "<fiscalReceiptAmount>1050</fiscalReceiptAmount>" +
            "<fiscalReceiptDate>26/1/2026</fiscalReceiptDate>" +
            "<fiscalReceiptTime>12:34:56</fiscalReceiptTime>" +
            "<zRepNumber>7</zRepNumber>" +
            "</addInfo>" +
            "</response>" +
            "</soapenv:Body>" +
            "</soapenv:Envelope>";

        var r = EposResponseParser.Parse(xml);

        Assert.True(r.Success);
        Assert.Equal(2, r.Status);
        Assert.Equal(74, r.LastCommand);
        Assert.Equal(20110, r.PrinterStatus);
        Assert.Equal(123, r.FiscalReceiptNumber);
        Assert.Equal(7, r.ZReportNumber);
        Assert.Equal(10.50m, r.TotalAmount);
        Assert.NotNull(r.FiscalDateTime);
    }
}
