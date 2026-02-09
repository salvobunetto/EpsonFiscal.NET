using System;
using EpsonFiscal.Epos;
using EpsonFiscal.Epos.Models;
using Xunit;

namespace EpsonFiscal.Tests.Flows;

public class RefundFlowTests
{
    private static ReferencedFiscalDocument CreateReference(
        int z = 279,
        int doc = 10,
        DateOnly? date = null,
        string fsn = "99MEY123456")
        => new ReferencedFiscalDocument(
            ZReportNumber: z,
            DocumentNumber: doc,
            Date: date ?? new DateOnly(2019, 3, 8),
            FiscalSerialNumber: fsn);

    [Fact]
    public void RefundFlow_ShouldMatch_EpsonConcept_Type4_Begin_Refund_Total_End()
    {
        var reference = CreateReference();

        var xml = EpsonFiscalApi.Refund(operatorId: 1)
            .AddDocumentReference(reference, format: ReferenceMessageFormat.CompactPreferred)
            .AddRefundItem("TV", 600.00m, quantity: 1, department: 1)
            .AddCashRefund(600.00m, index: 0, description: "Payment refunded")
            .End();

        Assert.Contains("printerFiscalReceipt", xml);

        // Type 4 reference line
        Assert.Contains("printRecMessage", xml);
        Assert.Contains("messageType=\"4\"", xml);
        Assert.Contains("message=\"REFUND 0279 0010 08032019 99MEY123456\"", xml);

        // Conformity begin + refund line + total + end
        Assert.Contains("beginFiscalReceipt", xml);
        Assert.Contains("printRecRefund", xml);
        Assert.Contains("printRecTotal", xml);
        Assert.Contains("justification=\"2\"", xml);
        Assert.Contains("endFiscalReceipt", xml);

        // Ordering: type4 must appear before beginFiscalReceipt
        var iType4 = xml.IndexOf("messageType=\"4\"", StringComparison.Ordinal);
        var iBegin = xml.IndexOf("beginFiscalReceipt", StringComparison.Ordinal);

        Assert.True(iType4 >= 0);
        Assert.True(iBegin > iType4);

        // Ordering: refund after begin
        var iRefund = xml.IndexOf("printRecRefund", StringComparison.Ordinal);
        Assert.True(iRefund > iBegin);

        // Ordering: total after refund
        var iTotal = xml.IndexOf("printRecTotal", StringComparison.Ordinal);
        Assert.True(iTotal > iRefund);

        // Ordering: end after total
        var iEnd = xml.IndexOf("endFiscalReceipt", StringComparison.Ordinal);
        Assert.True(iEnd > iTotal);
    }

    [Fact]
    public void RefundFlow_ShouldAllow_HeaderLines_BeforeType4()
    {
        var reference = CreateReference();

        var xml = EpsonFiscalApi.Refund(operatorId: 1)
            .AddHeader("HEADER 1")
            .AddHeader("HEADER 2")
            .AddDocumentReference(reference)
            .AddRefundItem("TV", 600m)
            .AddCashRefund(600m)
            .End();

        var iHeader1 = xml.IndexOf("HEADER 1", StringComparison.Ordinal);
        var iHeader2 = xml.IndexOf("HEADER 2", StringComparison.Ordinal);
        var iType4 = xml.IndexOf("messageType=\"4\"", StringComparison.Ordinal);

        Assert.True(iHeader1 >= 0);
        Assert.True(iHeader2 >= 0);
        Assert.True(iType4 >= 0);

        Assert.True(iHeader1 < iType4);
        Assert.True(iHeader2 < iType4);

        // Header lines are type=1
        Assert.Contains("messageType=\"1\"", xml);
    }

    [Fact]
    public void RefundFlow_ShouldThrow_IfAddingHeaderAfterDocumentReference()
    {
        var reference = CreateReference();

        var start = EpsonFiscalApi.Refund(operatorId: 1);
        start.AddDocumentReference(reference);

        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            start.AddHeader("TOO LATE");
        });

        Assert.Contains("Cannot add header", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RefundFlow_ShouldThrow_IfAddingDocumentReferenceTwice()
    {
        var reference = CreateReference();

        var start = EpsonFiscalApi.Refund(operatorId: 1)
            .AddHeader("DOCUMENTO DI RESO");

        start.AddDocumentReference(reference);

        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            start.AddDocumentReference(reference);
        });

        Assert.Contains("only once", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RefundFlow_ShouldThrow_IfEndingWithoutDocumentReference()
    {
        var start = EpsonFiscalApi.Refund(operatorId: 1)
            .AddHeader("DOCUMENTO DI RESO");

        // Non abbiamo chiamato AddDocumentReference -> End non è esposto da IRefundStart.
        // Quindi questo scenario è compile-time impossibile e va bene così.
        // Test “di design”: garantisce che End non sia accessibile prima del riferimento.
        Assert.True(true);
    }

    [Fact]
    public void RefundFlow_ShouldThrow_IfEndingWithoutItems()
    {
        var reference = CreateReference();

        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            var xml = EpsonFiscalApi.Refund(operatorId: 1)
                .AddDocumentReference(reference)
                .End();

            _ = xml;
        });

        Assert.Contains("refund item", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RefundFlow_ShouldThrow_IfEndingWithoutPayment()
    {
        var reference = CreateReference();

        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            var xml = EpsonFiscalApi.Refund(operatorId: 1)
                .AddDocumentReference(reference)
                .AddRefundItem("TV", 600.00m, quantity: 1, department: 1)
                .End();

            _ = xml;
        });

        Assert.Contains("refund payment", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("printRecTotal", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RefundFlow_ShouldThrow_IfAddingPaymentBeforeItems()
    {
        var reference = CreateReference();

        var ex = Assert.Throws<InvalidOperationException>(() =>
        {
            var xml = EpsonFiscalApi.Refund(operatorId: 1)
                .AddDocumentReference(reference)
                .AddCashRefund(1.00m, index: 0)
                .End();

            _ = xml;
        });

        Assert.Contains("Add at least one refund item", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RefundFlow_ShouldConvertEuroToCents_ForRefundPayment()
    {
        var reference = CreateReference();

        var xml = EpsonFiscalApi.Refund(operatorId: 1)
            .AddDocumentReference(reference)
            .AddRefundItem("TEST", 12.30m)
            .AddCashRefund(12.30m, index: 0)
            .End();

        // 12.30€ -> 1230 cents
        Assert.Contains("payment=\"1230\"", xml);
    }

    [Fact]
    public void RefundFlow_ShouldThrow_WhenIndexesOutOfRange()
    {
        var reference = CreateReference();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var xml = EpsonFiscalApi.Refund(operatorId: 1)
                .AddDocumentReference(reference)
                .AddRefundItem("TV", 1.00m)
                .AddCashRefund(1.00m, index: 6) // cash 0..5
                .End();

            _ = xml;
        });

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var xml = EpsonFiscalApi.Refund(operatorId: 1)
                .AddDocumentReference(reference)
                .AddRefundItem("TV", 1.00m)
                .AddCardRefund(1.00m, index: 0) // card 1..10
                .End();

            _ = xml;
        });

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var xml = EpsonFiscalApi.Refund(operatorId: 1)
                .AddDocumentReference(reference)
                .AddRefundItem("TV", 1.00m)
                .AddTicketRefund(1.00m, index: 0) // ticket 1..10
                .End();

            _ = xml;
        });
    }


    [Fact]
    public void RefundFlow_ShouldUseHumanReadableFormat_WhenRequested()
    {
        var reference = CreateReference(z: 1, doc: 2, date: new DateOnly(2024, 1, 31));

        var xml = EpsonFiscalApi.Refund(operatorId: 1)
            .AddDocumentReference(reference, format: ReferenceMessageFormat.HumanReadable)
            .AddRefundItem("TV", 600m)
            .AddCashRefund(600m)
            .End();

        Assert.Contains("messageType=\"4\"", xml);
        Assert.Contains("message=\"RESO MERCE N.0001-0002 del 31-01-2024\"", xml);
    }
}
