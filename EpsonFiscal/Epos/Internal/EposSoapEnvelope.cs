// src/EpsonFiscal.Epos/Internal/EposSoapEnvelope.cs
using System.Text;
using System.Xml;

namespace EpsonFiscal.Epos.Internal;

internal static class EposSoapEnvelope
{
    public static string Build(Action<XmlWriter> bodyWriter)
    {
        var settings = new XmlWriterSettings
        {
            OmitXmlDeclaration = false,
            Encoding = Encoding.UTF8,
            Indent = false
        };

        var sb = new StringBuilder(4096);
        using var xw = XmlWriter.Create(sb, settings);

        xw.WriteStartDocument();
        xw.WriteStartElement("s", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
        xw.WriteStartElement("s", "Body", "http://schemas.xmlsoap.org/soap/envelope/");

        bodyWriter(xw);

        xw.WriteEndElement(); // Body
        xw.WriteEndElement(); // Envelope
        xw.WriteEndDocument();
        xw.Flush();

        return sb.ToString();
    }
}
