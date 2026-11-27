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
            Encoding = new UTF8Encoding(false),
            Indent = false
        };

        using var stream = new MemoryStream(4096);
        using var xw = XmlWriter.Create(stream, settings);

        xw.WriteStartDocument();
        xw.WriteStartElement("s", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
        xw.WriteStartElement("s", "Body", "http://schemas.xmlsoap.org/soap/envelope/");

        bodyWriter(xw);

        xw.WriteEndElement(); // Body
        xw.WriteEndElement(); // Envelope
        xw.WriteEndDocument();
        xw.Flush();

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
