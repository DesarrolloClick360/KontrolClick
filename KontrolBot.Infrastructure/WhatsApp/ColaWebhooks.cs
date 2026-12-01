using System.Threading.Channels;

namespace KontrolBot.Infrastructure.WhatsApp;

/// <summary>Despierta al procesador apenas llega un webhook (sin esperar al siguiente sondeo).</summary>
internal sealed class ColaWebhooks
{
    private readonly Channel<bool> _senal = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    public void Avisar() => _senal.Writer.TryWrite(true);

    public async Task EsperarAsync(TimeSpan maximo, CancellationToken ct)
    {
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(ct);
        limite.CancelAfter(maximo);
        try
        {
            await _senal.Reader.ReadAsync(limite.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            // Pasó el tiempo máximo sin avisos: se vuelve a revisar la bandeja de todos modos.
        }
    }
}
