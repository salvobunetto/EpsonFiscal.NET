using EpsonFiscal.Epos;
using Xunit;

namespace EpsonFiscal.Tests;

public class EposFiscalReceiptBuilderTests
{
    [Fact]
    public void Builder_ShouldGenerate_SoapEnvelopeAndFiscalReceipt()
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

        // XmlWriter deve escapare correttamente &
        Assert.Contains("A&amp;B", xml);
    }

    [Fact]
    public void Builder_ShouldGenerate_CashPayment_WithCorrectPaymentTypeAndIndex()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 10.00m)
            .AddCashPayment(10.00m, index: 0)
            .End();

        Assert.Contains("paymentType=\"0\"", xml); // Cash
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

        Assert.Contains("paymentType=\"2\"", xml); // Credit/Credit card
        Assert.Contains("index=\"1\"", xml);
    }

    [Fact]
    public void Builder_ShouldGenerate_TicketPayment()
    {
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 5.00m)
            .AddTicketPayment(5.00m, index: 1)
            .End();

        Assert.Contains("paymentType=\"3\"", xml); // Ticket
        Assert.Contains("index=\"1\"", xml);
    }

    [Fact]
    public void Builder_ShouldConvertEuroToCents_ForPayment()
    {
        // 12.30€ => 1230 cent
        var xml = EposFiscalReceiptBuilder
            .Begin()
            .AddItem("TEST", 12.30m)
            .AddCashPayment(12.30m, index: 0)
            .End();

        Assert.Contains("payment=\"1230\"", xml);
    }

    [Fact]
    public void Builder_ShouldThrow_WhenCashIndexOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            EposFiscalReceiptBuilder
                .Begin()
                .AddItem("TEST", 1.00m)
                .AddCashPayment(1.00m, index: 6) // cash valid: 0..5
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
                .AddTicketPayment(1.00m, index: 0) // ticket valid: 1..10
                .End();
        });
    }
}
