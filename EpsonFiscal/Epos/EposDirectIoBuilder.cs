// src/EpsonFiscal.Epos/EposDirectIoBuilder.cs
using System.Globalization;
using System.Xml;
using EpsonFiscal.Epos.Internal;

namespace EpsonFiscal.Epos;

/// <summary>
/// Builder per comandi diretti (printerCommand/directIO), utile per seriale o info RT.
/// </summary>
public static class EposDirectIoBuilder
{
    public static string Build(int command, string data = "01", int operatorId = 1)
    {
        return EposSoapEnvelope.Build(xw =>
        {
            xw.WriteStartElement("printerCommand");

            xw.WriteStartElement("directIO");
            xw.WriteAttributeString("command", command.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("data", data);
            xw.WriteEndElement();

            xw.WriteEndElement(); // printerCommand
        });
    }
}
