using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Epos;

/// <summary>
/// Unique Entrypoint for build ePOS-Fiscal Request (printerFiscalReceipt)
/// and native commands (printerCommand/directIO).
/// </summary>
public static class EpsonFiscalApi
{
    // ----------------------------
    // Fiscal receipts (printerFiscalReceipt)
    // ----------------------------

    /// <summary>Sale / commercial document.</summary>
    public static EposFiscalReceiptBuilder Sale(int operatorId = 1)
        => EposFiscalReceiptBuilder.Begin(operatorId);

    /// <summary>Commercial Refund Document (Reso) - RT only.</summary>
    public static EposFiscalReceiptBuilder Refund(
        ReferencedFiscalDocument reference,
        int operatorId = 1,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred,
        bool includeBeginFiscalReceiptForConformity = true)
        => EposFiscalReceiptBuilder.BeginCommercialRefund(
            reference,
            format,
            operatorId,
            includeBeginFiscalReceiptForConformity);

    /// <summary>Commercial Void Document (Annullamento) manuale - RT only.</summary>
    public static EposFiscalReceiptBuilder VoidManual(
        ReferencedFiscalDocument reference,
        int operatorId = 1,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred,
        bool includeBeginFiscalReceiptForConformity = true)
        => EposFiscalReceiptBuilder.BeginCommercialVoidManual(
            reference,
            format,
            operatorId,
            includeBeginFiscalReceiptForConformity);

    // ----------------------------
    // DirectIO / Native commands (printerCommand)
    // ----------------------------

    /// <summary>
    /// Automatic Commercial Void using DirectIO native command 1078 (RT only).
    /// Returns a SOAP XML to be posted to /cgi-bin/fpmate.cgi.
    /// </summary>
    public static string VoidAuto1078(
        ReferencedFiscalDocument reference,
        int operatorId,
        int timeoutMs = 10000,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred)
        => EposCommercialVoidAutoBuilder.Build1078(reference, operatorId, timeoutMs, format);

    /// <summary>
    /// Generic DirectIO builder for advanced use-cases.
    /// </summary>
    public static string DirectIo(int command, string data, int timeoutMs = 10000)
        => EposDirectIoBuilder.Build(command, data, timeoutMs);
}
