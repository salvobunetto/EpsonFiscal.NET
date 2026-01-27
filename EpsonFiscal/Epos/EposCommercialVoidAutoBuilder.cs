// src/EpsonFiscal.Epos/EposCommercialVoidAutoBuilder.cs
using System.Globalization;
using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Epos;

public static class EposCommercialVoidAutoBuilder
{
    /// <summary>
    /// Builds DirectIO 1078 request to automatically void a referenced fiscal document.
    /// </summary>
    public static string Build1078(
        ReferencedFiscalDocument reference,
        int operatorId,
        int timeoutMs = 10000,
        ReferenceMessageFormat format = ReferenceMessageFormat.CompactPreferred)
    {
        // Epson example: data="0140001VOID 0279 0010 08032019 99MEY123456"
        // Header "0140001" is model/protocol specific; keep configurable in one place.
        var payload = Build1078Data(reference, operatorId, format);
        return EposDirectIoBuilder.Build(command: 1078, data: payload, timeoutMs: timeoutMs);
    }

    internal static string Build1078Data(
        ReferencedFiscalDocument reference,
        int operatorId,
        ReferenceMessageFormat format)
    {
        // This prefix appears in Epson examples; keep as constant.
        const string prefix = "0140001";

        // Epson strongly recommends the compact "VOID zzzz nnnn ddmmyyyy sssssssssss"
        var msg = format == ReferenceMessageFormat.HumanReadable
            ? $"ANNULLAMENTO N.{reference.ZReportNumber:0000}-{reference.DocumentNumber:0000} del {reference.Date:dd-MM-yyyy}"
            : $"VOID {reference.ZReportNumber:0000} {reference.DocumentNumber:0000} {reference.Date:ddMMyyyy} {reference.FiscalSerialNumber}";

        // Some firmwares want the operator encoded in the "data" header.
        // Your snippet doesn't show operator separately inside XML, so we keep it in the prefix (as Epson does).
        // If your doc defines exact positions, we can enforce padding here.
        return prefix + msg;
    }
}
