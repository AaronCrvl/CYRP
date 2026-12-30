using Microsoft.Extensions.AI;

public sealed class ClienteFalso(string texto) : IChatClient
{
    public int Chamadas { get; private set; }
    public ChatOptions? Opcoes { get; private set; }
    public List<ChatMessage> Mensagens { get; } = [];
    public ChatFinishReason Fim { get; init; } = ChatFinishReason.Stop;

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        Chamadas++;
        Opcoes = options;
        Mensagens.AddRange(messages);
        return Task.FromResult(new ChatResponse(
            new ChatMessage(ChatRole.Assistant, texto)) { FinishReason = Fim });
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}