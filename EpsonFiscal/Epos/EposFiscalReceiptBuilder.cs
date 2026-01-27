// src/EpsonFiscal.Epos/EposFiscalReceiptBuilder.cs
using System.Globalization;
using System.Xml;
using EpsonFiscal.Epos.Internal;
using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Epos;

/// <summary>
/// Builder ePOS-Fiscal per documenti fiscali (printerFiscalReceipt).
/// Include: Sale (scontrino), Commercial Refund (reso), Commercial Void (annullo - manuale) e helper DirectIO payload (void automatico 1078 è in EposDirectIoBuilder/Helpers).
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

    #region Start / Root

    /// <summary>
    /// Sale / Commercial Document.
    /// </summary>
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

    #endregion

    #region Items (Sale)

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

    #endregion

    #region Totals / Payments

    /// <summary>
    /// Epson printRecTotal:
    /// - paymentType: 0 Cash, 1 Cheque, 2 Credit/Card, 3 Ticket
    /// - index: Cash 0..5, Credit 0, CreditCard 1..10, Ticket 1..10 (per guida Epson)
    /// - payment: amount in cents (commonly)
    /// </summary>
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

    public EposFiscalReceiptBuilder AddTicketPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO TICKET")
    {
        if (index < 1 || index > 10) throw new ArgumentOutOfRangeException(nameof(index), "Ticket index must be 1..10");
        return AddTotal(description, PaymentType.Ticket, amountEuro, index);
    }

    #endregion

    #region Refund / Void (Commercial documents - RT)

    /// <summary>
    /// Commercial Refund Document (Documento di Reso) opening.
    /// Must start with printRecMessage type=4:
    /// "REFUND zzzz nnnn ddmmyyyy sssssssssss" (preferred)
    /// or "RESO MERCE N.zzzz-nnnn del dd-mm-yyyy"
    /// beginFiscalReceipt is not required, but can be added for conformity (after printRecMessage).
    /// </summary>
    public static EposFiscalReceiptBuilder BeginCommercialRefund(
        ReferencedFiscalDocument reference,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred,
        int operatorId = 1,
        bool includeBeginFiscalReceiptForConformity = true)
    {
        var b = new EposFiscalReceiptBuilder(operatorId);

        b._steps.Add(xw =>
        {
            xw.WriteStartElement("printerFiscalReceipt");

            var msg = BuildRefundReferenceMessage(reference, format);

            // Type 4 must be the first command in the sequence (after optional type 1 header lines).
            xw.WriteStartElement("printRecMessage");
            xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("messageType", "4");
            xw.WriteAttributeString("index", "1");
            xw.WriteAttributeString("font", "1");
            xw.WriteAttributeString("message", msg);
            xw.WriteEndElement();

            if (includeBeginFiscalReceiptForConformity)
            {
                xw.WriteStartElement("beginFiscalReceipt");
                xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
                xw.WriteEndElement();
            }
        });

        return b;
    }

    /// <summary>
    /// Commercial Void Document opening (manual).
    /// Must start with printRecMessage type=4:
    /// "VOID zzzz nnnn ddmmyyyy sssssssssss" (preferred)
    /// or "ANNULLAMENTO N.zzzz-nnnn del dd-mm-yyyy"
    /// beginFiscalReceipt is not required, but can be added for conformity (after printRecMessage).
    /// Note: if EJ finds the reference, printer may auto-print and ignore subsequent commands.
    /// </summary>
    public static EposFiscalReceiptBuilder BeginCommercialVoidManual(
        ReferencedFiscalDocument reference,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred,
        int operatorId = 1,
        bool includeBeginFiscalReceiptForConformity = true)
    {
        var b = new EposFiscalReceiptBuilder(operatorId);

        b._steps.Add(xw =>
        {
            xw.WriteStartElement("printerFiscalReceipt");

            var msg = BuildVoidReferenceMessage(reference, format);

            xw.WriteStartElement("printRecMessage");
            xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("messageType", "4");
            xw.WriteAttributeString("index", "1");
            xw.WriteAttributeString("font", "1");
            xw.WriteAttributeString("message", msg);
            xw.WriteEndElement();

            if (includeBeginFiscalReceiptForConformity)
            {
                xw.WriteStartElement("beginFiscalReceipt");
                xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
                xw.WriteEndElement();
            }
        });

        return b;
    }

    /// <summary>
    /// Adds an optional header line (type 1) before the mandatory type 4 REFUND/VOID line.
    /// Use only immediately after BeginCommercialRefund/BeginCommercialVoidManual and before adding items.
    /// </summary>
    public EposFiscalReceiptBuilder AddHeaderLine(string text, int? operatorId = null)
    {
        var op = operatorId ?? _operatorId;

        _steps.Insert(1, xw => // after root open, before type 4 line (we ensure ordering by insertion)
        {
            xw.WriteStartElement("printRecMessage");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("messageType", "1");
            xw.WriteAttributeString("index", "1");
            xw.WriteAttributeString("font", "1");
            xw.WriteAttributeString("message", text);
            xw.WriteEndElement();
        });

        return this;
    }

    // NOTE:
    // Epson supports dedicated refund tags (printRecRefund/printRecRefundAdjustment) depending on mode.
    // Here we keep it minimal and vendor-safe: you can reuse AddItem/AddDiscount + AddTotal sequence
    // for non-Ndc commercial mode, or extend later with refund-specific tags if you want.

    #endregion

    #region End / Close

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

    #endregion

    #region Helpers

    private static int ToCents(decimal euro)
        => (int)Math.Round(euro * 100m, 0, MidpointRounding.AwayFromZero);

    private static string BuildRefundReferenceMessage(ReferencedFiscalDocument r, ReferenceMessageFormat format)
        => format switch
        {
            ReferenceMessageFormat.HumanReadable =>
                $"RESO MERCE N.{r.ZReportNumber:0000}-{r.DocumentNumber:0000} del {r.Date:dd-MM-yyyy}",
            _ =>
                $"REFUND {r.ZReportNumber:0000} {r.DocumentNumber:0000} {r.Date:ddMMyyyy} {r.FiscalSerialNumber}"
        };

    private static string BuildVoidReferenceMessage(ReferencedFiscalDocument r, ReferenceMessageFormat format)
        => format switch
        {
            ReferenceMessageFormat.HumanReadable =>
                $"ANNULLAMENTO N.{r.ZReportNumber:0000}-{r.DocumentNumber:0000} del {r.Date:dd-MM-yyyy}",
            _ =>
                $"VOID {r.ZReportNumber:0000} {r.DocumentNumber:0000} {r.Date:ddMMyyyy} {r.FiscalSerialNumber}"
        };

    #endregion
}
