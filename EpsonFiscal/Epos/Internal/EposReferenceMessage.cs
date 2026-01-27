using System.Globalization;
using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Epos.Internal;

internal static class EposReferenceMessage
{
    public static string BuildRefund(ReferencedFiscalDocument r, ReferenceMessageFormat format)
        => format switch
        {
            ReferenceMessageFormat.HumanReadable =>
                $"RESO MERCE N.{r.ZReportNumber:0000}-{r.DocumentNumber:0000} del {r.Date:dd-MM-yyyy}",
            _ =>
                $"REFUND {r.ZReportNumber:0000} {r.DocumentNumber:0000} {r.Date:ddMMyyyy} {r.FiscalSerialNumber}"
        };

    public static string BuildVoid(ReferencedFiscalDocument r, ReferenceMessageFormat format)
        => format switch
        {
            ReferenceMessageFormat.HumanReadable =>
                $"ANNULLAMENTO N.{r.ZReportNumber:0000}-{r.DocumentNumber:0000} del {r.Date:dd-MM-yyyy}",
            _ =>
                $"VOID {r.ZReportNumber:0000} {r.DocumentNumber:0000} {r.Date:ddMMyyyy} {r.FiscalSerialNumber}"
        };
}
