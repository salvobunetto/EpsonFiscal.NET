using System.Globalization;
using System.Xml;
using EpsonFiscal.Epos.Internal;
using EpsonFiscal.Epos.Models;

namespace EpsonFiscal.Epos.Builders;

/// <summary>
/// Builder ePOS for documento non fiscale (printerNonFiscal).
/// </summary>
public sealed class EposNonFiscalDocumentBuilder
{
    private readonly List<Action<XmlWriter>> _steps = new();
    private readonly int _operatorId;

    private EposNonFiscalDocumentBuilder(int operatorId)
    {
        _operatorId = operatorId;
    }

    public static EposNonFiscalDocumentBuilder Begin(int operatorId = 1)
    {
        var b = new EposNonFiscalDocumentBuilder(operatorId);

        b._steps.Add(xw =>
        {
            xw.WriteStartElement("printerNonFiscal");

            xw.WriteStartElement("beginNonFiscal");
            xw.WriteAttributeString("operator", operatorId.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();
        });

        return b;
    }

    public EposNonFiscalDocumentBuilder AddText(string text, FontType fontType = FontType.Normal, int? operatorId = null)
    {
        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printNormal");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("font", ((int)fontType).ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("data", text);
            xw.WriteEndElement();
        });

        return this;
    }

    public EposNonFiscalDocumentBuilder AddQrCode(string text, int? operatorId = null)
    {
        var op = operatorId ?? _operatorId;

        _steps.Add(xw =>
        {
            xw.WriteStartElement("printBarCode");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteAttributeString("qRCodeAlignment", "1");
            xw.WriteAttributeString("qRCodeSize", "6");
            xw.WriteAttributeString("qRCodeErrorCorrection", "0");
            xw.WriteAttributeString("codeType", "92");
            xw.WriteAttributeString("code", text);
            xw.WriteEndElement();
        });

        return this;
    }

    public string End(int? operatorId = null)
    {
        var op = operatorId ?? _operatorId;

        return EposSoapEnvelope.Build(xw =>
        {
            foreach (var s in _steps) s(xw);

            xw.WriteStartElement("endNonFiscal");
            xw.WriteAttributeString("operator", op.ToString(CultureInfo.InvariantCulture));
            xw.WriteEndElement();

            xw.WriteEndElement(); // printerNonFiscal
        });
    }
}
