// src/EpsonFiscal.Epos/EposHttpClient.cs
using System.Net.Http.Headers;
using System.Text;
using EpsonFiscal.Abstractions;

namespace EpsonFiscal.Epos;

public sealed class EposHttpClient : IEposProtocolClient
{
    private readonly HttpClient _http;

    public EposHttpClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> PostAsync(Uri endpoint, string soapXml, CancellationToken ct = default)
    {
        using var content = new StringContent(soapXml, Encoding.UTF8, "text/xml");
        content.Headers.ContentType = new MediaTypeHeaderValue("text/xml") { CharSet = "utf-8" };

        using var resp = await _http.PostAsync(endpoint, content, ct).ConfigureAwait(false);
        var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        // Epson spesso ritorna 200 con success=false: non facciamo EnsureSuccessStatusCode().
        return body;
    }
}
