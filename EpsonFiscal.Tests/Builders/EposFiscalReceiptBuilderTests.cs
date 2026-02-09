using EpsonFiscal.Epos.Builders;
using Xunit;

namespace EpsonFiscal.Tests.Builders;

public class EposFiscalReceiptBuilderTests
{
    [Fact]
    public void Builder_ShouldGenerate_SoapEnvelopeAndFiscalReceipt_AndEscape()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("A&B", 12.30m, quantity: 1)
            .AddCashPayment(12.30m, index: 0, description: "CASH")
            .End();

        Assert.Contains("Envelope", xml);
        Assert.Contains("Body", xml);
        Assert.Contains("printerFiscalReceipt", xml);
        Assert.Contains("beginFiscalReceipt", xml);
        Assert.Contains("printRecItem", xml);
        Assert.Contains("printRecTotal", xml);

        Assert.Contains("A&amp;B", xml); // escaping
    }

    [Fact]
    public void Builder_ShouldConvertEuroToCents_ForPayment()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 12.30m)
            .AddCashPayment(12.30m, index: 0)
            .End();

        Assert.Contains("payment=\"1230\"", xml);
    }

    [Fact]
    public void Builder_ShouldGenerate_CashPayment_WithCorrectPaymentTypeAndIndex()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 10.00m)
            .AddCashPayment(10.00m, index: 0)
            .End();

        Assert.Contains("paymentType=\"0\"", xml);
        Assert.Contains("index=\"0\"", xml);
    }

    [Fact]
    public void Builder_ShouldGenerate_CardPayment_WithCorrectPaymentTypeAndIndex()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 20.00m)
            .AddCardPayment(20.00m, index: 1)
            .End();

        Assert.Contains("paymentType=\"2\"", xml);
        Assert.Contains("index=\"1\"", xml);
    }

    [Fact]
    public void Builder_ShouldGenerate_TicketPayment_WithCorrectPaymentTypeAndIndex()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 5.00m)
            .AddTicketPayment(5.00m, index: 1)
            .End();

        Assert.Contains("paymentType=\"3\"", xml);
        Assert.Contains("index=\"1\"", xml);
    }

    [Fact]
    public void Builder_ShouldAllow_MultiplePayments()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 30.00m)
            .AddCardPayment(20.00m, index: 1)
            .AddTicketPayment(10.00m, index: 1)
            .End();

        Assert.True(CountOccurrences(xml, "printRecTotal") >= 2);
    }

    [Fact]
    public void Builder_ShouldThrow_WhenCashIndexOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            EposFiscalReceiptBuilder
                .Begin()
                .AddItem("TEST", 1.00m)
                .AddCashPayment(1.00m, index: 6) // 0..5
                .End();
        });
    }

    [Fact]
    public void Builder_ShouldThrow_WhenCardIndexOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            EposFiscalReceiptBuilder
                .Begin()
                .AddItem("TEST", 1.00m)
                .AddCardPayment(1.00m, index: 0) // 1..10
                .End();
        });
    }

    [Fact]
    public void Builder_ShouldThrow_WhenTicketIndexOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            EposFiscalReceiptBuilder
                .Begin()
                .AddItem("TEST", 1.00m)
                .AddTicketPayment(1.00m, index: 0) // 1..10
                .End();
        });
    }

    private static int CountOccurrences(string s, string token)
    {
        var count = 0;
        var idx = 0;

        while ((idx = s.IndexOf(token, idx, StringComparison.Ordinal)) >= 0)
        {
            count++;
            idx += token.Length;
        }

        return count;
    }
}
