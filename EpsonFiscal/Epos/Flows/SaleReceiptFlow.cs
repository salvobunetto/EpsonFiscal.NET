using EpsonFiscal.Epos.Internal;
using EpsonFiscal.Epos.Models;
using EpsonFiscal.Epos.Validation;
using EpsonFiscal.Interfaces.Sale;
using System.Globalization;
using System.Xml;

namespace EpsonFiscal.Epos.Flows;

internal sealed class SaleReceiptFlow :
    ISaleStart,
    ISaleWithItems,
    ISaleWithPayments,
    ISaleWithExtras
{
    private readonly List<Action<XmlWriter>> _steps = new();
    private readonly int _operatorId;

    private bool _hasItems;
    private bool _hasPayments;
    private bool _extrasLocked;

    internal SaleReceiptFlow(int operatorId)
    {
        _operatorId = operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printerFiscalReceipt");

            xw.WriteStartElement("beginFiscalReceipt");
            xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();
        });
    }

    #region Items

    public ISaleWithItems AddItem(
        string description,
        decimal unitPrice,
        decimal quantity = 1m,
        int department = 1,
        int? operatorId = null)
    {
        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printRecItem");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("description", description);
            xw.WriteAttributeString("quantity", quantity.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("unitPrice", unitPrice.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("department", department.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("justification", "1");
            xw.WriteEndElement();
        });

        _hasItems = true;
        return this;
    }

    public ISaleWithItems AddDiscount(
        string description,
        decimal amount,
        int department = 1,
        int? operatorId = null)
    {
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

    // ISaleWithItems -> payments transition (interface expects ISaleWithPayments)
    ISaleWithPayments ISaleWithItems.AddCashPayment(decimal amountEuro, int index, string description)
        => AddCashPayment(amountEuro, index, description);

    ISaleWithPayments ISaleWithItems.AddCardPayment(decimal amountEuro, int index, string description)
        => AddCardPayment(amountEuro, index, description);

    ISaleWithPayments ISaleWithItems.AddTicketPayment(decimal amountEuro, int index, string description)
        => AddTicketPayment(amountEuro, index, description);

    #endregion

    #region Payments (state)

    public ISaleWithPayments AddCashPayment(decimal amountEuro, int index = 0, string description = "PAGAMENTO CONTANTI")
    {
        EnsureCanAddPayment();
        if (index < 0 || index > 5) throw new ArgumentOutOfRangeException(nameof(index), "Cash index must be 0..5");
        return AddTotal(description, PaymentType.Cash, amountEuro, index);
    }

    public ISaleWithPayments AddCardPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO ELETTRONICO")
    {
        EnsureCanAddPayment();
        if (index < 1 || index > 10) throw new ArgumentOutOfRangeException(nameof(index), "Card index must be 1..10");
        return AddTotal(description, PaymentType.CreditCard, amountEuro, index);
    }

    public ISaleWithPayments AddTicketPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO TICKET")
    {
        EnsureCanAddPayment();
        if (index < 1 || index > 10) throw new ArgumentOutOfRangeException(nameof(index), "Ticket index must be 1..10");
        return AddTotal(description, PaymentType.Ticket, amountEuro, index);
    }

    private SaleReceiptFlow AddTotal(string description, PaymentType paymentType, decimal amountEuro, int index)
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
            xw.WriteAttributeString("justification", "1");
            xw.WriteEndElement();
        });

        _hasPayments = true;
        return this;
    }

    public ISaleWithExtras WithExtras()
    {
        if (!_hasPayments)
            throw new InvalidOperationException("WithExtras() is available only after at least one payment has been added.");

        _extrasLocked = true;
        return this;
    }

    public string End(int? operatorId = null)
        => BuildAndValidate(operatorId);

    #endregion

    #region Extras (final optional state)

    ISaleWithExtras ISaleWithExtras.AddText(string text, FontType font, int? operatorId)
    {
        EnsureExtrasState();
        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printRecMessage");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("messageType", "3");
            xw.WriteAttributeString("index", "1");
            xw.WriteAttributeString("font", ((int)font).ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("message", text);
            xw.WriteEndElement();
        });

        return this;
    }

    ISaleWithExtras ISaleWithExtras.AddQrCode(string data, int? operatorId)
    {
        EnsureExtrasState();
        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printBarCode");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("codeType", "92"); // QR Code
            xw.WriteAttributeString("code", data);
            xw.WriteEndElement();
        });

        return this;
    }

    ISaleWithExtras ISaleWithExtras.AddBarCode(string data, BarCodeType type, int? operatorId)
    {
        EnsureExtrasState();
        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printBarCode");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("codeType", ((int)type).ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("code", data);
            xw.WriteEndElement();
        });

        return this;
    }

    string ISaleWithExtras.End(int? operatorId)
        => BuildAndValidate(operatorId);

    #endregion

    #region Build + Validate

    private string BuildAndValidate(int? operatorId)
    {
        if (!_hasItems)
            throw new InvalidOperationException("At least one item is required.");

        if (!_hasPayments)
            throw new InvalidOperationException("At least one payment is required.");

        var op = operatorId ?? _operatorId;

        var xml = EposSoapEnvelope.Build(xw =>
        {
            foreach (var s in _steps) s(xw);

            xw.WriteStartElement("endFiscalReceipt");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();

            xw.WriteEndElement(); // printerFiscalReceipt
        });

        EposFiscalXmlValidator.ValidateFiscalReceiptOrThrow(xml);
        return xml;
    }

    #endregion

    #region Guards

    private void EnsureCanAddPayment()
    {
        if (!_hasItems)
            throw new InvalidOperationException("At least one item is required before adding payments.");

        if (_extrasLocked)
            throw new InvalidOperationException("Cannot add payments after WithExtras(). Add all payments before extras.");
    }

    private void EnsureExtrasState()
    {
        if (!_extrasLocked)
            throw new InvalidOperationException("Extras are available only after calling WithExtras().");
    }

    private static string FormatPayment(decimal euro)
    {
        if (euro < 0m || euro > 9999999.99m || decimal.Round(euro, 2) != euro)
            throw new ArgumentOutOfRangeException(nameof(euro), "Payment must be a non-negative euro amount with at most two decimals.");
        return euro.ToString("0.00", CultureInfo.InvariantCulture);
    }

    #endregion
}
