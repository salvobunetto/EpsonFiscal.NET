namespace EpsonFiscal.Abstractions;

public interface IEposProtocolClient
{
    Task<string> PostAsync(Uri endpoint, string soapXml, CancellationToken ct = default);
}