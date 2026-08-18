using System;
using Network;
using Network.Lobby;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public class LobbyMatchController : NetworkBehaviour
{
    [SerializeField] private int minimumPlayers = 2;

    private NetworkList<LobbyPlayerData> _players;

    private NetworkVariable<LobbyMatchState> _matchState =
        new(
            LobbyMatchState.WaitingForPlayers,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public event Action LobbyChanged;

    public int PlayerCount =>
        _players?.Count ?? 0;

    public int MinimumPlayers =>
        minimumPlayers;

    public LobbyMatchState MatchState =>
        _matchState.Value;

    public bool CanStartMatch =>
        IsSpawned &&
        _matchState.Value ==
        LobbyMatchState.ReadyToStart;

    private void Awake()
    {
        _players =
            new NetworkList<LobbyPlayerData>(
                null,
                NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server
            );
    }

    public override void OnNetworkSpawn()
    {
        _players.OnListChanged +=
            HandlePlayerListChanged;

        _matchState.OnValueChanged +=
            HandleMatchStateChanged;

        if (IsServer)
        {
            NetworkManager
                    .OnClientConnectedCallback +=
                HandleClientConnected;

            NetworkManager
                    .OnClientDisconnectCallback +=
                HandleClientDisconnected;

            RegisterAlreadyConnectedClients();

            RecalculateMatchStateServer();
        }

        LobbyChanged?.Invoke();

        Debug.Log(
            $"[Lobby] Spawned | " +
            $"Server={IsServer} | " +
            $"LocalClientId=" +
            $"{NetworkManager.LocalClientId} | " +
            $"State={_matchState.Value}"
        );
    }

    public override void OnNetworkDespawn()
    {
        _players.OnListChanged -=
            HandlePlayerListChanged;

        _matchState.OnValueChanged -=
            HandleMatchStateChanged;

        if (NetworkManager != null &&
            IsServer)
        {
            NetworkManager
                    .OnClientConnectedCallback -=
                HandleClientConnected;

            NetworkManager
                    .OnClientDisconnectCallback -=
                HandleClientDisconnected;
        }
    }

    public LobbyPlayerData GetPlayer(
        int index)
    {
        return _players[index];
    }

    public bool TryGetPlayer(
        ulong clientId,
        out LobbyPlayerData player)
    {
        int index =
            FindPlayerIndex(clientId);

        if (index < 0)
        {
            player = default;
            return false;
        }

        player = _players[index];
        return true;
    }

    public bool TryGetLocalPlayer(
        out LobbyPlayerData player)
    {
        if (NetworkManager == null)
        {
            player = default;
            return false;
        }

        return TryGetPlayer(
            NetworkManager.LocalClientId,
            out player
        );
    }

    public void ToggleLocalReady()
    {
        if (_matchState.Value ==
            LobbyMatchState.LoadingArena)
        {
            return;
        }

        if (!TryGetLocalPlayer(
                out LobbyPlayerData localPlayer))
        {
            Debug.LogWarning(
                "[Lobby] Local player " +
                "not found."
            );

            return;
        }

        SetReadyRpc(
            !localPlayer.IsReady
        );
    }

    [Rpc(
        SendTo.Server,
        InvokePermission =
            RpcInvokePermission.Everyone
    )]
    private void SetReadyRpc(
        bool isReady,
        RpcParams rpcParams = default)
    {
        if (_matchState.Value ==
            LobbyMatchState.LoadingArena)
        {
            Debug.LogWarning(
                "[Lobby] Ready change rejected. " +
                "Arena is loading."
            );

            return;
        }

        ulong senderClientId =
            rpcParams.Receive.SenderClientId;

        int playerIndex =
            FindPlayerIndex(
                senderClientId
            );

        if (playerIndex < 0)
        {
            Debug.LogWarning(
                $"[Lobby] Client " +
                $"{senderClientId} " +
                $"is not registered."
            );

            return;
        }

        LobbyPlayerData player =
            _players[playerIndex];

        if (player.IsReady == isReady)
            return;

        player.IsReady =
            isReady;

        _players[playerIndex] =
            player;

        Debug.Log(
            $"[Lobby] Client " +
            $"{senderClientId} | " +
            $"Ready={isReady}"
        );
    }

    public void StartMatchAsHost()
    {
        if (!IsServer)
        {
            Debug.LogWarning(
                "[Lobby] Only server " +
                "can start match."
            );

            return;
        }

        if (_matchState.Value !=
            LobbyMatchState.ReadyToStart)
        {
            Debug.LogWarning(
                "[Lobby] Match is not " +
                "ready to start."
            );

            return;
        }

        NetworkSceneFlow sceneFlow =
            NetworkManager.GetComponent<
                NetworkSceneFlow>();

        if (sceneFlow == null)
        {
            Debug.LogError(
                "[Lobby] NetworkSceneFlow " +
                "not found."
            );

            return;
        }

        // Lobby đã chính thức bị khóa.
        _matchState.Value =
            LobbyMatchState.LoadingArena;

        bool started =
            sceneFlow.LoadArena();

        if (!started)
        {
            Debug.LogError(
                "[Lobby] Failed to start " +
                "Arena scene transition."
            );

            // Scene không bắt đầu load.
            // Khôi phục state Lobby.
            RecalculateMatchStateServer();
            return;
        }

        Debug.Log(
            "[Lobby] Arena scene " +
            "transition started."
        );
    }

    private void RegisterAlreadyConnectedClients()
    {
        foreach (
            ulong clientId
            in NetworkManager
                .ConnectedClientsIds)
        {
            AddPlayerServer(
                clientId
            );
        }
    }

    private void HandleClientConnected(
        ulong clientId)
    {
        if (!IsServer)
            return;

        AddPlayerServer(
            clientId
        );
    }

    private void HandleClientDisconnected(
        ulong clientId)
    {
        if (!IsServer)
            return;

        RemovePlayerServer(
            clientId
        );
    }

    private void AddPlayerServer(
        ulong clientId)
    {
        if (FindPlayerIndex(clientId)
            >= 0)
        {
            return;
        }

        _players.Add(
            new LobbyPlayerData(
                clientId,
                false
            )
        );

        Debug.Log(
            $"[Lobby] Added Client " +
            $"{clientId}"
        );
    }

    private void RemovePlayerServer(
        ulong clientId)
    {
        int index =
            FindPlayerIndex(
                clientId
            );

        if (index < 0)
            return;

        _players.RemoveAt(
            index
        );

        Debug.Log(
            $"[Lobby] Removed Client " +
            $"{clientId}"
        );
    }

    private int FindPlayerIndex(
        ulong clientId)
    {
        for (int i = 0;
             i < _players.Count;
             i++)
        {
            if (_players[i].ClientId ==
                clientId)
            {
                return i;
            }
        }

        return -1;
    }

    private void HandlePlayerListChanged(
        NetworkListEvent<
            LobbyPlayerData> changeEvent)
    {
        if (IsServer)
        {
            RecalculateMatchStateServer();
        }

        Debug.Log(
            $"[Lobby] List Changed | " +
            $"Type={changeEvent.Type} | " +
            $"Count={_players.Count}"
        );

        LobbyChanged?.Invoke();
    }

    private void HandleMatchStateChanged(
        LobbyMatchState previousValue,
        LobbyMatchState newValue)
    {
        Debug.Log(
            $"[Lobby State] " +
            $"{previousValue} -> " +
            $"{newValue}"
        );

        LobbyChanged?.Invoke();
    }

    private void RecalculateMatchStateServer()
    {
        if (!IsServer)
            return;

        // Khi đã bắt đầu scene transition,
        // Lobby state không được quay lại.
        if (_matchState.Value ==
            LobbyMatchState.LoadingArena)
        {
            return;
        }

        if (_players.Count <
            minimumPlayers)
        {
            _matchState.Value =
                LobbyMatchState
                    .WaitingForPlayers;

            return;
        }

        for (int i = 0;
             i < _players.Count;
             i++)
        {
            if (!_players[i].IsReady)
            {
                _matchState.Value =
                    LobbyMatchState
                        .WaitingForReady;

                return;
            }
        }

        _matchState.Value =
            LobbyMatchState
                .ReadyToStart;
    }
}