using Microsoft.AspNetCore.SignalR.Client;

namespace Degenesis.UI.Blazor.Extensions;

public class RoomConnectionService(
    AuthenticatedHttpClientService authHttpClient,
    IHttpClientFactory httpClientFactory) : IAsyncDisposable
{
    private readonly AuthenticatedHttpClientService _authHttpClient = authHttpClient;
    private readonly Uri _apiBaseAddress = httpClientFactory.CreateClient("API").BaseAddress
        ?? throw new InvalidOperationException("The API base URL is not configured.");
    private HubConnection? _connection;
    private Guid _currentIdRoom;
    private readonly List<Action<HubConnection>> _connectionReadyCallbacks = [];

    public HubConnection? Connection => _connection;
    public Guid CurrentIdRoom => _currentIdRoom;

    public bool IsForRoom(Guid roomId) => _connection is not null && _currentIdRoom == roomId;

    public async Task<HubConnection> GetOrCreateAsync(Guid roomId)
    {
        if (_connection is not null)
        {
            if (_currentIdRoom == roomId)
                return _connection;

            await _connection.SendAsync("LeaveRoom", _currentIdRoom.ToString());
            await _connection.DisposeAsync();
            _connection = null;
        }

        _currentIdRoom = roomId;

        _connection = new HubConnectionBuilder()
            .WithUrl(new Uri(_apiBaseAddress, "roomchathub"), options =>
            {
                options.AccessTokenProvider = async () =>
                {
                    var token = await _authHttpClient.GetTokenAsync();
                    return token ?? string.Empty;
                };
            })
            .WithAutomaticReconnect()
            .Build();

        await _connection.StartAsync();
        await _connection.SendAsync("JoinRoom", roomId.ToString());

        foreach (var callback in _connectionReadyCallbacks)
            callback(_connection);

        return _connection;
    }

    public void OnConnectionReady(Action<HubConnection> callback)
    {
        if (_connection is not null)
            callback(_connection);
        else
            _connectionReadyCallbacks.Add(callback);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            if (_connection.State == HubConnectionState.Connected)
                await _connection.SendAsync("LeaveRoom", _currentIdRoom.ToString());
            await _connection.DisposeAsync();
        }
        GC.SuppressFinalize(this);
    }
}