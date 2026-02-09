using System.Globalization;
using EpsonFiscal.Epos.Builders;

namespace EpsonFiscal.Epos;

/// <summary>
/// Helpers for ePOS-Fiscal report commands inside <printerFiscalReport>.
/// </summary>
public static class EposFiscalReportHelper
{
    public static string DisplayText(int operatorId, string text)
    {
        if (operatorId <= 0)
            throw new ArgumentOutOfRangeException(nameof(operatorId));
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        return EposCommandEnvelopeBuilder.BuildEmpty(
            EposRootElement.PrinterFiscalReport,
            "displayText",
            xw =>
            {
                xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
                xw.WriteAttributeString("data", text);
            });
    }

    public static string PrintZReport(int operatorId, int timeoutSeconds = 30)
    {
        if (operatorId <= 0)
            throw new ArgumentOutOfRangeException(nameof(operatorId));
        if (timeoutSeconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(timeoutSeconds));

        return EposCommandEnvelopeBuilder.BuildEmpty(
            EposRootElement.PrinterFiscalReport,
            "printZReport",
            xw =>
            {
                xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
                xw.WriteAttributeString("timeout", timeoutSeconds.ToString(CultureInfo.InvariantCulture));
            });
    }

    /// <summary>
    /// Builds a full ZReport request optionally preceded by a displayText.
    /// Example:
    /// <printerFiscalReport>
    ///   <displayText operator="1" data="..." />
    ///   <printZReport operator="1" timeout="30" />
    /// </printerFiscalReport>
    /// </summary>
    public static string ZReport(
        int operatorId = 1,
        int timeoutSeconds = 30,
        string? displayText = null)
    {
        if (operatorId <= 0)
            throw new ArgumentOutOfRangeException(nameof(operatorId));
        if (timeoutSeconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(timeoutSeconds));

        if (displayText is not null && displayText.Length == 0)
            displayText = null;

        return EposCommandEnvelopeBuilder.Build(
            EposRootElement.PrinterFiscalReport,
            xw =>
            {
                if (displayText is not null)
                {
                    xw.WriteStartElement("displayText");
                    xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
                    xw.WriteAttributeString("data", displayText);
                    xw.WriteEndElement(); // displayText
                }

                xw.WriteStartElement("printZReport");
                xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
                xw.WriteAttributeString("timeout", timeoutSeconds.ToString(CultureInfo.InvariantCulture));
                xw.WriteEndElement(); // printZReport
            });
    }
}
