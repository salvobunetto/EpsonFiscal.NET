using System.Xml;
using EpsonFiscal.Epos.Internal;

namespace EpsonFiscal.Epos.Builders;

public enum EposRootElement
{
    PrinterCommand,
    PrinterFiscalReport
}

/// <summary>
/// Single builder for ePOS SOAP envelopes where only the root element changes.
/// Supports:
/// - <printerCommand>...</printerCommand>
/// - <printerFiscalReport>...</printerFiscalReport>
/// </summary>
public static class EposCommandEnvelopeBuilder
{
    public static string Build(EposRootElement root, Action<XmlWriter> writeBody)
    {
        if (writeBody is null)
            throw new ArgumentNullException(nameof(writeBody));

        return EposSoapEnvelope.Build(xw =>
        {
            xw.WriteStartElement(ToRootName(root));
            writeBody(xw);
            xw.WriteEndElement(); // root
        });
    }

    /// <summary>
    /// Convenience helper for a single empty element (no children) with attributes.
    /// </summary>
    public static string BuildEmpty(
        EposRootElement root,
        string elementName,
        Action<XmlWriter>? writeAttributes = null)
    {
        if (string.IsNullOrWhiteSpace(elementName))
            throw new ArgumentException("Element name cannot be null/empty.", nameof(elementName));

        return Build(root, xw =>
        {
            xw.WriteStartElement(elementName);
            writeAttributes?.Invoke(xw);
            xw.WriteEndElement();
        });
    }

    private static string ToRootName(EposRootElement root) => root switch
    {
        EposRootElement.PrinterCommand => "printerCommand",
        EposRootElement.PrinterFiscalReport => "printerFiscalReport",
        _ => throw new ArgumentOutOfRangeException(nameof(root), root, "Unsupported root element.")
    };
}
