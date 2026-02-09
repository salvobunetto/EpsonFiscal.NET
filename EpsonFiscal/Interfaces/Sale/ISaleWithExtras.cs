using EpsonFiscal.Epos.Models;

public interface ISaleWithExtras
{
    ISaleWithExtras AddText(string text, FontType font = FontType.Normal, int? operatorId = null);
    ISaleWithExtras AddQrCode(string data, int? operatorId = null);
    ISaleWithExtras AddBarCode(string data, BarCodeType type, int? operatorId = null);

    string End(int? operatorId = null);
}