using EpsonFiscal.Epos;
using EpsonFiscal.Epos.Models;
using Xunit;

namespace EpsonFiscal.Tests.Flows;

public class SaleFlowTests
{
    [Fact]
    public void Sale_ShouldBuild_FiscalReceipt_WithItemAndPayment()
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

        Assert.Contains("paymentType=\"0\"", xml); // Cash
        Assert.Contains("index=\"0\"", xml);
        Assert.Contains("payment=\"1.00\"", xml); // euros
    }

    [Fact]
    public void Sale_ShouldAllow_MultiplePartialPayments()
    {
        var xml = EpsonFiscalApi.Sale()
            .AddItem("TEST", 30.00m)
            .AddCardPayment(20.00m, index: 1)
            .AddTicketPayment(10.00m, index: 1)
            .End();

        // deve contenere due totali
        Assert.True(CountOccurrences(xml, "<printRecTotal") >= 2);

        Assert.Contains("paymentType=\"2\"", xml); // Card
        Assert.Contains("paymentType=\"3\"", xml); // Ticket
    }

    [Fact]
    public void Sale_ShouldEscape_XmlText()
    {
        var xml = EpsonFiscalApi.Sale()
            .AddItem("A&B", 12.30m)
            .AddCashPayment(12.30m, index: 0)
            .End();

        Assert.Contains("A&amp;B", xml);
    }

    [Fact]
    public void Sale_ShouldThrow_WhenIndexesOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            EpsonFiscalApi.Sale()
                .AddItem("TEST", 1.00m)
                .AddCashPayment(1.00m, index: 6) // cash 0..5
                .End();
        });

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            EpsonFiscalApi.Sale()
                .AddItem("TEST", 1.00m)
                .AddCardPayment(1.00m, index: 0) // card 1..10
                .End();
        });

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            EpsonFiscalApi.Sale()
                .AddItem("TEST", 1.00m)
                .AddTicketPayment(1.00m, index: 0) // ticket 1..10
                .End();
        });
    }

    [Fact]
    public void Sale_WithExtras_ShouldAllow_Text_Qr_Barcode_AndEnd()
    {
        var xml = EpsonFiscalApi.Sale()
            .AddItem("TEST", 10.00m)
            .AddCashPayment(10.00m, index: 0)
            .WithExtras()
                .AddText("Grazie!", FontType.Bold)
                .AddQrCode("https://example.com")
                .AddBarCode("1234567890123", BarCodeType.Ean13)
            .End();

        Assert.Contains("printRecMessage", xml);
        Assert.Contains("Grazie!", xml);

        // QR
        Assert.Contains("printBarCode", xml);
        Assert.Contains("codeType=\"92\"", xml);
        Assert.Contains("code=\"https://example.com\"", xml);

        // Barcode
        Assert.Contains($"codeType=\"{(int)BarCodeType.Ean13}\"", xml);
        Assert.Contains("code=\"1234567890123\"", xml);

        Assert.Contains("endFiscalReceipt", xml);
    }

    [Theory]
    [InlineData(1, "150.00")]
    [InlineData(3, "450.00")]
    public void Sale_UsesEuroPaymentsAndUtf8(int quantity, string expectedPayment)
    {
        var xml = EpsonFiscalApi.Sale()
            .AddItem("PRODUCT A", 150m, quantity: quantity)
            .AddCashPayment(150m * quantity)
            .End();
        Assert.Contains("encoding=\"utf-8\"", xml);
        var document = System.Xml.Linq.XDocument.Load(new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml)));
        var item = document.Descendants("printRecItem").Single();
        Assert.Equal("PRODUCT A", (string?)item.Attribute("description"));
        Assert.Equal("150", (string?)item.Attribute("unitPrice"));
        Assert.Equal(quantity.ToString(System.Globalization.CultureInfo.InvariantCulture), (string?)item.Attribute("quantity"));
        var total = document.Descendants("printRecTotal").Single();
        Assert.Equal(expectedPayment, (string?)total.Attribute("payment"));
        Assert.Equal("0", (string?)total.Attribute("paymentType"));
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        if (string.IsNullOrEmpty(haystack) || string.IsNullOrEmpty(needle)) return 0;

        int count = 0;
        int idx = 0;
        while ((idx = haystack.IndexOf(needle, idx, StringComparison.Ordinal)) >= 0)
        {
            count++;
            idx += needle.Length;
        }
        return count;
    }
}
