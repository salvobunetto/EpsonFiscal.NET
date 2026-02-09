using EpsonFiscal.Epos;
using Xunit;

namespace EpsonFiscal.Tests.Validation;

public class EpsonFiscalValidationTests
{
    [Fact]
    public void ValidateXml_ShouldNotThrow_ForValidSaleXml()
    {
        var xml = EpsonFiscalApi.Sale()
            .AddItem("TEST", 1.00m)
            .AddCashPayment(1.00m, index: 0)
            .End();

        EpsonFiscalApi.ValidateXml(xml);
        Assert.True(true);
    }

    [Fact]
    public void ValidateXml_ShouldThrow_OnMalformedXml()
    {
        Assert.ThrowsAny<Exception>(() => EpsonFiscalApi.ValidateXml("<not-xml"));
    }

    [Fact]
    public void ValidateXml_ShouldThrow_WhenMissingPayment()
    {
        var xml =
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
            "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\">" +
            "<s:Body>" +
            "<printerFiscalReceipt>" +
            "<beginFiscalReceipt operator=\"1\" />" +
            "<printRecItem operator=\"1\" description=\"X\" quantity=\"1\" unitPrice=\"100\" department=\"1\" justification=\"1\" />" +
            "<endFiscalReceipt operator=\"1\" />" +
            "</printerFiscalReceipt>" +
            "</s:Body></s:Envelope>";

        Assert.Throws<InvalidOperationException>(() => EpsonFiscalApi.ValidateXml(xml));
    }
}
