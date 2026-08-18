using System.Collections.Generic;
using Network.Lobby;
using Network.Lobby.UI;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUIController :
    MonoBehaviour
{
    [Header("Lobby")] [SerializeField] private LobbyMatchController lobby;

    [Header("Player List")] [SerializeField]
    private Transform playersContainer;

    [SerializeField] private LobbyPlayerRow playerRowPrefab;

    [Header("Texts")] [SerializeField] private TMP_Text connectionText;

    [SerializeField] private TMP_Text statusText;

    [Header("Buttons")] [SerializeField] private Button readyButton;

    [SerializeField] private TMP_Text readyButtonText;

    [SerializeField] private Button startMatchButton;

    private readonly Dictionary<
        ulong,
        LobbyPlayerRow> _rows = new();

    private void OnEnable()
    {
        if (lobby != null)
        {
            lobby.LobbyChanged +=
                Refresh;
        }

        if (readyButton != null)
        {
            readyButton.onClick.AddListener(
                HandleReadyClicked
            );
        }

        if (startMatchButton != null)
        {
            startMatchButton.onClick.AddListener(
                HandleStartMatchClicked
            );
        }
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        if (lobby != null)
        {
            lobby.LobbyChanged -=
                Refresh;
        }

        if (readyButton != null)
        {
            readyButton.onClick.RemoveListener(
                HandleReadyClicked
            );
        }

        if (startMatchButton != null)
        {
            startMatchButton.onClick.RemoveListener(
                HandleStartMatchClicked
            );
        }
    }

    private void HandleReadyClicked()
    {
        if (lobby == null)
            return;

        lobby.ToggleLocalReady();
    }

    private void HandleStartMatchClicked()
    {
        if (lobby == null)
            return;

        lobby.StartMatchAsHost();
    }

    private void Refresh()
    {
        NetworkManager networkManager =
            NetworkManager.Singleton;

        if (networkManager == null ||
            !networkManager.IsListening)
        {
            connectionText.text =
                "Network not running.";

            readyButton.interactable =
                false;

            startMatchButton.interactable =
                false;

            return;
        }

        RefreshConnectionInfo(
            networkManager
        );

        RefreshPlayerRows(
            networkManager.LocalClientId
        );

        RefreshReadyButton();

        RefreshStartMatchButton(
            networkManager
        );

        RefreshStatus();
    }

    private void RefreshConnectionInfo(
        NetworkManager networkManager)
    {
        string role;

        if (networkManager.IsHost)
        {
            role = "HOST";
        }
        else if (networkManager.IsServer)
        {
            role = "SERVER";
        }
        else
        {
            role = "CLIENT";
        }

        connectionText.text =
            $"{role} | " +
            $"Local ClientId: " +
            $"{networkManager.LocalClientId}";
    }

    private void RefreshPlayerRows(
        ulong localClientId)
    {
        HashSet<ulong> seenClients =
            new();

        for (int i = 0;
             i < lobby.PlayerCount;
             i++)
        {
            LobbyPlayerData player =
                lobby.GetPlayer(i);

            seenClients.Add(
                player.ClientId
            );

            if (!_rows.TryGetValue(
                    player.ClientId,
                    out LobbyPlayerRow row))
            {
                row =
                    Instantiate(
                        playerRowPrefab,
                        playersContainer
                    );

                _rows.Add(
                    player.ClientId,
                    row
                );
            }

            row.Bind(
                player,
                localClientId
            );
        }

        List<ulong> disconnected =
            new();

        foreach (
            KeyValuePair<
                ulong,
                LobbyPlayerRow> pair
            in _rows)
        {
            if (!seenClients.Contains(
                    pair.Key))
            {
                disconnected.Add(
                    pair.Key
                );
            }
        }

        foreach (
            ulong clientId
            in disconnected)
        {
            Destroy(
                _rows[clientId]
                    .gameObject
            );

            _rows.Remove(
                clientId
            );
        }
    }

    private void RefreshReadyButton()
    {
        if (!lobby.TryGetLocalPlayer(
                out LobbyPlayerData localPlayer))
        {
            readyButton.interactable =
                false;

            readyButtonText.text =
                "READY";

            return;
        }

        bool lobbyLocked =
            lobby.MatchState ==
            LobbyMatchState.LoadingArena;

        readyButton.interactable =
            !lobbyLocked;

        readyButtonText.text =
            localPlayer.IsReady
                ? "UNREADY"
                : "READY";
    }

    private void RefreshStartMatchButton(
        NetworkManager networkManager)
    {
        bool isHost =
            networkManager.IsHost;

        startMatchButton
            .gameObject
            .SetActive(isHost);

        startMatchButton.interactable =
            isHost &&
            lobby.MatchState ==
            LobbyMatchState.ReadyToStart;
    }

    private void RefreshStatus()
    {
        switch (lobby.MatchState)
        {
            case LobbyMatchState.WaitingForPlayers:
                statusText.text =
                    $"Waiting for players " +
                    $"({lobby.PlayerCount}/" +
                    $"{lobby.MinimumPlayers})";

                break;

            case LobbyMatchState.WaitingForReady:
                statusText.text =
                    "Waiting for all players " +
                    "to be ready.";

                break;

            case LobbyMatchState.ReadyToStart:
                statusText.text =
                    "All players are ready.";

                break;

            case LobbyMatchState.LoadingArena:
                statusText.text =
                    "Loading Arena...";

                break;
        }
    }
}