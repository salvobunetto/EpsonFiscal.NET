// src/EpsonFiscal.Epos/EposDirectIoBuilder.cs
using System.Globalization;
using EpsonFiscal.Epos.Internal;

namespace EpsonFiscal.Epos;

public static class EposDirectIoBuilder
{
    public static string Build(int command, string data, int timeoutMs = 10000)
    {
        return EposSoapEnvelope.Build(xw =>
        {
            xw.WriteStartElement("printerCommand");

            xw.WriteStartElement("directIO");
            xw.WriteAttributeString("command", command.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("data", data);
            xw.WriteAttributeString("timeout", timeoutMs.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement(); // directIO

            xw.WriteEndElement(); // printerCommand
        });
    }
}
