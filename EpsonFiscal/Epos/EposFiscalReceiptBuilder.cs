// src/EpsonFiscal.Epos/EposFiscalReceiptBuilder.cs
using System.Globalization;
using System.Xml;
using EpsonFiscal.Epos.Internal;
using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Epos;

/// <summary>
/// Builder ePOS-Fiscal per scontrino fiscale (printerFiscalReceipt).
/// Usa XmlWriter per evitare XML rotto (escaping + cultura).
/// </summary>
public sealed class EposFiscalReceiptBuilder
{
    private readonly List<Action<XmlWriter>> _steps = new();
    private readonly int _operatorId;

    private EposFiscalReceiptBuilder(int operatorId)
    {
        _operatorId = operatorId;
    }

    public static EposFiscalReceiptBuilder Begin(int operatorId = 1)
    {
        var b = new EposFiscalReceiptBuilder(operatorId);

        b._steps.Add(xw =>
        {
            xw.WriteStartElement("printerFiscalReceipt");

            xw.WriteStartElement("beginFiscalReceipt");
            xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();
        });

        return b;
    }

    public EposFiscalReceiptBuilder AddItem(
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

        return this;
    }

    /// <summary>
    /// Sconto come printRecItemAdjustment (adjustmentType=2).
    /// </summary>
    public EposFiscalReceiptBuilder AddDiscount(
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

    public EposFiscalReceiptBuilder AddTotal(
    string description,
    PaymentType paymentType,
    decimal paymentAmountEuro,
    int index,
    int? operatorId = null)
    {
        var op = operatorId ?? _operatorId;
        var cents = ToCents(paymentAmountEuro);

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printRecTotal");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("description", description);

            // Epson: importo pagamento (spesso in centesimi interi)
            xw.WriteAttributeString("payment", cents.ToString(CultureInfo.InvariantCulture));

            xw.WriteAttributeString("paymentType", ((int)paymentType).ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("index", index.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("justification", "1");
            xw.WriteEndElement();
        });

        return this;
    }

    public EposFiscalReceiptBuilder AddCashPayment(decimal amountEuro, int index = 0, string description = "PAGAMENTO CONTANTI")
    {
        if (index < 0 || index > 5) throw new ArgumentOutOfRangeException(nameof(index), "Cash index must be 0..5");
        return AddTotal(description, PaymentType.Cash, amountEuro, index);
    }

    public EposFiscalReceiptBuilder AddCardPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO ELETTRONICO")
    {
        if (index < 1 || index > 10) throw new ArgumentOutOfRangeException(nameof(index), "Card index must be 1..10");
        return AddTotal(description, PaymentType.CreditCard, amountEuro, index);
    }

    public EposFiscalReceiptBuilder AddTicketPayment(
    decimal amountEuro,
    int index = 1,
    string description = "PAGAMENTO TICKET")
    {
        if (index < 1 || index > 10)
            throw new ArgumentOutOfRangeException(nameof(index), "Ticket index must be 1..10");

        return AddTotal(
            description,
            PaymentType.Ticket,
            amountEuro,
            index);
    }


    public string End(int? operatorId = null)
    {
        var op = operatorId ?? _operatorId;

        return EposSoapEnvelope.Build(xw =>
        {
            foreach (var s in _steps) s(xw);

            xw.WriteStartElement("endFiscalReceipt");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();

            xw.WriteEndElement(); // printerFiscalReceipt
        });
    }

    private static int ToCents(decimal euro)
    {
        // Epson spesso lavora in centesimi interi
        return (int)Math.Round(euro * 100m, 0, MidpointRounding.AwayFromZero);
    }

}
