using System.Globalization;
using EpsonFiscal.Epos.Builders;

namespace EpsonFiscal.Epos;

/// <summary>
/// Helpers for standard ePOS-Print commands inside <printerCommand>.
/// (No directIO, no fiscal/non-fiscal documents.)
/// </summary>
public static class EposPrinterCommandHelper
{
    /// <summary>
    /// Epson pattern: data starts with "00 " (control prefix) then the visible text.
    /// Example: <displayText operator="1" data="00 Hello" />
    /// </summary>
    public static string DisplayText(int operatorId, string text)
    {
        if (operatorId <= 0)
            throw new ArgumentOutOfRangeException(nameof(operatorId));
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        var data = text.StartsWith("00 ", StringComparison.Ordinal)
            ? text
            : $"00 {text}";

        return EposCommandEnvelopeBuilder.BuildEmpty(
            EposRootElement.PrinterCommand,
            "displayText",
            xw =>
            {
                xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
                xw.WriteAttributeString("data", data);
            });
    }

    /// <summary>
    /// Opens the cash drawer.
    /// Epson: <openDrawer operator="" />
    /// </summary>
    public static string OpenDrawer(int operatorId)
    {
        if (operatorId <= 0)
            throw new ArgumentOutOfRangeException(nameof(operatorId));

        return EposCommandEnvelopeBuilder.BuildEmpty(
            EposRootElement.PrinterCommand,
            "openDrawer",
            xw => xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture)));
    }

    /// <summary>
    /// Blanks the customer display.
    /// Epson: <clearText operator="" />
    /// </summary>
    public static string ClearText(int operatorId)
    {
        if (operatorId <= 0)
            throw new ArgumentOutOfRangeException(nameof(operatorId));

        return EposCommandEnvelopeBuilder.BuildEmpty(
            EposRootElement.PrinterCommand,
            "clearText",
            xw => xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture)));
    }
}
