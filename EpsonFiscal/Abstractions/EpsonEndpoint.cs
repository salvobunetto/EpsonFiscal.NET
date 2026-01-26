namespace EpsonFiscal.Abstractions;

public sealed record EpsonEndpoint(string Host, int Port = 80)
{
    public Uri BuildFpmateUri(int timeoutMs = 500)
        => new($"http://{Host}:{Port}/cgi-bin/fpmate.cgi?timeout={timeoutMs}");
}
