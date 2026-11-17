namespace ProjectKermitTheFrog;

public interface IPlayer
{
    string Name { get; set; }
    string ConnectionId { get; }
    bool Connected { get; }
    event Action<IPlayer>? PlayerConnected;
    event Action<IPlayer>? PlayerDisconnected;
    void ConnectPlayer(string connectionId, CancellationToken connectionCancellationToken);
    void DisconnectPlayer();
}

public class Player : IPlayer
{
    public string Name { get; set; }
    public string? ConnectionId { get; private set; }
    public bool Connected { get; private set; }
    public event Action<IPlayer>? PlayerConnected;
    public event Action<IPlayer>? PlayerDisconnected;
    private IDisposable? _connectionCancellationTokenDisposable;

    public Player(string name)
    {
        Name = name;
        DisconnectPlayer();
    }

    public Player(string name, string connectionId, CancellationToken connectionCancellationToken)
    {
        Name = name;
        ConnectPlayer(connectionId, connectionCancellationToken);
    }

    public void ConnectPlayer(string connectionId, CancellationToken connectionCancellationToken)
    {
        ConnectionId = connectionId;
        Connected = true;

        if (_connectionCancellationTokenDisposable != null)
        {
            _connectionCancellationTokenDisposable.Dispose();
        }

        _connectionCancellationTokenDisposable = connectionCancellationToken.Register(
            OnConnectionCancelled
        );

        PlayerConnected?.Invoke(this);
    }

    public void DisconnectPlayer()
    {
        ConnectionId = null;
        Connected = false;

        if (_connectionCancellationTokenDisposable != null)
        {
            _connectionCancellationTokenDisposable.Dispose();
        }

        PlayerDisconnected?.Invoke(this);
    }

    private void OnConnectionCancelled()
    {
        DisconnectPlayer();
    }
}
