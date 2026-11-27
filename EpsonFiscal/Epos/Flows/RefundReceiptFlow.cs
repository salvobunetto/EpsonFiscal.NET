using System.Globalization;
using System.Xml;
using EpsonFiscal.Epos.Internal;
using EpsonFiscal.Epos.Models;
using EpsonFiscal.Epos.Validation;
using EpsonFiscal.Interfaces.Refund;

namespace EpsonFiscal.Epos.Flows;

internal sealed class RefundReceiptFlow :
    IRefundStart,
    IRefundWithLines,
    IRefundReadyToEnd
{
    private readonly List<Action<XmlWriter>> _steps = new();
    private readonly int _operatorId;

    private bool _started;        // opener type4 inserted
    private bool _hasRefundItems;
    private bool _hasPayments;
    private bool _ended;

    private int _headerIndex = 1;

    internal RefundReceiptFlow(int operatorId)
    {
        _operatorId = operatorId;
        _steps.Add(xw => xw.WriteStartElement("printerFiscalReceipt"));
    }

    // ----------------------------
    // PRE-OPENER (type1 headers)
    // ----------------------------

    public IRefundStart AddHeader(string text, int? operatorId = null)
    {
        EnsureNotEnded();
        if (_started) throw new InvalidOperationException("Cannot add header lines after refund opener (type 4).");
        if (string.IsNullOrWhiteSpace(text)) return this;

        var op = operatorId ?? _operatorId;
        var headerText = text.Trim();
        var idx = _headerIndex++;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printRecMessage");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("messageType", "1");
            xw.WriteAttributeString("index", idx.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("font", "1");
            xw.WriteAttributeString("message", headerText);
            xw.WriteEndElement();
        });

        return this;
    }

    // ----------------------------
    // OPENER (type4 + optional begin)
    // ----------------------------

    public IRefundWithLines AddDocumentReference(
    ReferencedFiscalDocument reference,
    ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred)
    {
        EnsureNotEnded();
        if (_started) throw new InvalidOperationException("Refund opener already set. AddDocumentReference can be called only once.");

        _steps.Add(xw =>
        {
            var msg = BuildRefundType4Message(reference, format);

            xw.WriteStartElement("printRecMessage");
            xw.WriteAttributeString("operator", _operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("messageType", "4");
            xw.WriteAttributeString("message", msg);
            xw.WriteEndElement();

            xw.WriteStartElement("beginFiscalReceipt");
            xw.WriteAttributeString("operator", _operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();
        });

        _started = true;
        return this;
    }


    // ----------------------------
    // REFUND LINES
    // ----------------------------

    public IRefundWithLines AddRefundItem(string description, decimal unitPrice, decimal quantity = 1m, int department = 1, int? operatorId = null)
    {
        EnsureStarted();
        EnsureNotEnded();

        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printRecRefund");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("description", description);
            xw.WriteAttributeString("quantity", quantity.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("unitPrice", unitPrice.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("department", department.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("justification", "1");
            xw.WriteEndElement();
        });

        _hasRefundItems = true;
        return this;
    }

    public IRefundWithLines AddDiscount(string description, decimal amount, int department = 1, int? operatorId = null)
    {
        EnsureStarted();
        EnsureNotEnded();

        if (amount <= 0m) return this;

        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printRecItemAdjustment");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("adjustmentType", "2");
            xw.WriteAttributeString("description", description);
            xw.WriteAttributeString("amount", amount.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("department", department.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("justification", "1");
            xw.WriteEndElement();
        });

        return this;
    }

    // ----------------------------
    // PAYMENTS
    // ----------------------------

    public IRefundReadyToEnd AddCashRefund(decimal amountEuro, int index = 0, string description = "Payment refunded")
    {
        EnsureCanAddPayment();
        if (index < 0 || index > 5) throw new ArgumentOutOfRangeException(nameof(index), "Cash index must be 0..5");
        return AddTotal(description, PaymentType.Cash, amountEuro, index);
    }

    public IRefundReadyToEnd AddCardRefund(decimal amountEuro, int index = 1, string description = "Payment refunded")
    {
        EnsureCanAddPayment();
        if (index < 1 || index > 10) throw new ArgumentOutOfRangeException(nameof(index), "Card index must be 1..10");
        return AddTotal(description, PaymentType.CreditCard, amountEuro, index);
    }

    public IRefundReadyToEnd AddTicketRefund(decimal amountEuro, int index = 1, string description = "Payment refunded")
    {
        EnsureCanAddPayment();
        if (index < 1 || index > 10) throw new ArgumentOutOfRangeException(nameof(index), "Ticket index must be 1..10");
        return AddTotal(description, PaymentType.Ticket, amountEuro, index);
    }

    IRefundReadyToEnd IRefundReadyToEnd.AddCashRefund(decimal amountEuro, int index, string description)
        => AddCashRefund(amountEuro, index, description);

    IRefundReadyToEnd IRefundReadyToEnd.AddCardRefund(decimal amountEuro, int index, string description)
        => AddCardRefund(amountEuro, index, description);

    IRefundReadyToEnd IRefundReadyToEnd.AddTicketRefund(decimal amountEuro, int index, string description)
        => AddTicketRefund(amountEuro, index, description);

    public string End(int? operatorId = null) => BuildAndValidate(operatorId);
    string IRefundReadyToEnd.End(int? operatorId) => BuildAndValidate(operatorId);

    private RefundReceiptFlow AddTotal(string description, PaymentType paymentType, decimal amountEuro, int index)
    {
        var payment = FormatPayment(amountEuro);

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printRecTotal");
            xw.WriteAttributeString("operator", _operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("description", description);
            xw.WriteAttributeString("payment", payment);
            xw.WriteAttributeString("paymentType", ((int)paymentType).ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("index", index.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("justification", "2");
            xw.WriteEndElement();
        });

        _hasPayments = true;
        return this;
    }

    // ----------------------------
    // Build + Guards
    // ----------------------------

    private string BuildAndValidate(int? operatorId)
    {
        EnsureStarted();
        EnsureNotEnded();

        if (!_hasRefundItems)
            throw new InvalidOperationException("At least one refund item is required (printRecRefund).");

        if (!_hasPayments)
            throw new InvalidOperationException("At least one refund payment is required (printRecTotal).");

        var op = operatorId ?? _operatorId;

        var xml = EposSoapEnvelope.Build(xw =>
        {
            foreach (var s in _steps) s(xw);

            xw.WriteStartElement("endFiscalReceipt");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();

            xw.WriteEndElement(); // printerFiscalReceipt
        });

        EposRefundXmlValidator.ValidateRefundOrThrow(xml);
        _ended = true;
        return xml;
    }

    private void EnsureStarted()
    {
        if (!_started)
            throw new InvalidOperationException("Refund reference missing. Call AddDocumentReference(...) before adding items/payments.");
    }

    private void EnsureCanAddPayment()
    {
        EnsureStarted();
        EnsureNotEnded();

        if (!_hasRefundItems)
            throw new InvalidOperationException("Add at least one refund item before adding refund payments.");
    }

    private void EnsureNotEnded()
    {
        if (_ended)
            throw new InvalidOperationException("Flow has already ended.");
    }

    private static string FormatPayment(decimal euro)
    {
        if (euro < 0m || euro > 9999999.99m || decimal.Round(euro, 2) != euro)
            throw new ArgumentOutOfRangeException(nameof(euro));
        return euro.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private static string BuildRefundType4Message(ReferencedFiscalDocument r, ReferenceMessageFormat format)
        => format switch
        {
            ReferenceMessageFormat.CompactPreferred =>
                $"REFUND {r.ZReportNumber:0000} {r.DocumentNumber:0000} {r.Date:ddMMyyyy} {r.FiscalSerialNumber}",

            ReferenceMessageFormat.HumanReadable =>
                $"RESO MERCE N.{r.ZReportNumber:0000}-{r.DocumentNumber:0000} del {r.Date:dd-MM-yyyy}",

            _ =>
                $"REFUND {r.ZReportNumber:0000} {r.DocumentNumber:0000} {r.Date:ddMMyyyy} {r.FiscalSerialNumber}"
        };
}
