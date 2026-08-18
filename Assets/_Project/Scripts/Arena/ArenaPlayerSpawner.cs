using System;
using _Project.Scripts.Arena.Data;
using Network;
using Unity.Netcode;
using UnityEngine;

namespace _Project.Scripts.Arena
{
    [RequireComponent(typeof(NetworkObject))]
    [RequireComponent(typeof(ArenaMatchController))]
    public class ArenaPlayerSpawner : NetworkBehaviour
    {
        [Header("Player")] [SerializeField] private NetworkObject _playerPrefab;

        [Header("Spawn Points")] [SerializeField]
        private ArenaSpawnPoints _spawnPoints;

        private ArenaMatchController _arenaMatchController;
        private NetworkSceneFlow _sceneFlow;

        private void Awake()
        {
            _arenaMatchController = GetComponent<ArenaMatchController>();
        }

        public override void OnNetworkSpawn()
        {
            if (!IsServer)
            {
                return;
            }

            _arenaMatchController.MatchStateChanged += HandleMatchStateChanged;
            _sceneFlow = NetworkManager.GetComponent<NetworkSceneFlow>();

            if (_sceneFlow != null)
            {
                _sceneFlow.SceneEventReceived += HandleSceneEvent;
            }
            else
            {
                Debug.LogError("[ArenaPlayerSpawner] " + "NetworkSceneFlow not found.");
            }

            TrySpawnInitialPlayers();
        }

        public override void OnNetworkDespawn()
        {
            if (!IsServer)
            {
                return;
            }

            if (_arenaMatchController != null)
            {
                _arenaMatchController.MatchStateChanged -= HandleMatchStateChanged;
            }

            if (_sceneFlow != null)
            {
                _sceneFlow.SceneEventReceived -= HandleSceneEvent;
            }
        }

        private void HandleMatchStateChanged(ArenaMatchState previousState, ArenaMatchState newState)
        {
            if (!IsServer)
            {
                return;
            }

            if (newState != ArenaMatchState.SceneReady)
            {
                return;
            }

            SpawnAllConnectedPlayersServer();
        }

        private void TrySpawnInitialPlayers()
        {
            if (!IsServer)
            {
                return;
            }

            if (_arenaMatchController.MatchState != ArenaMatchState.SceneReady)
            {
                return;
            }

            SpawnAllConnectedPlayersServer();
        }

        private void SpawnAllConnectedPlayersServer()
        {
            Debug.Log(
                "[ArenaPlayerSpawner] " +
                "Spawning connected players..."
            );

            foreach (ulong clientId in NetworkManager.ConnectedClientsIds)
            {
                SpawnPlayerIfMissingServer(clientId);
            }
        }

        private void SpawnPlayerIfMissingServer(ulong clientId)
        {
            if (!IsServer)
            {
                return;
            }

            if (!NetworkManager.ConnectedClients.ContainsKey(clientId))
            {
                Debug.LogWarning($"[ArenaPlayerSpawner] " + $"Client {clientId} " + $"is no longer connected.");

                return;
            }

            NetworkObject existingPlayer = NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId);
            if (existingPlayer != null)
            {
                Debug.Log($"[ArenaPlayerSpawner] " + $"Client {clientId} already " + $"has PlayerObject " +
                          $"{existingPlayer.NetworkObjectId}. " + $"Skipping duplicate spawn.");

                return;
            }

            if (_playerPrefab == null)
            {
                Debug.LogError($"[ArenaPlayerSpawner] " + $"Player prefab is not assigned.");
                return;
            }

            if (_spawnPoints == null || !_spawnPoints.TryGetSpawnPoint(clientId, out Transform spawnPoint))
            {
                Debug.LogError(
                    $"[ArenaPlayerSpawner] " +
                    $"No SpawnPoint for " +
                    $"Client {clientId}."
                );

                return;
            }

            NetworkObject playerInstance = Instantiate(
                _playerPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            playerInstance.SpawnAsPlayerObject(clientId, true);
            Debug.Log(
                $"[ArenaPlayerSpawner] " +
                $"Spawned Player | " +
                $"ClientId={clientId} | " +
                $"NetworkObjectId=" +
                $"{playerInstance.NetworkObjectId} | " +
                $"Position=" +
                $"{spawnPoint.position}"
            );
        }

        private void HandleSceneEvent(SceneEvent sceneEvent)
        {
            if (!IsServer)
                return;

            if (_arenaMatchController.MatchState != ArenaMatchState.SceneReady)
            {
                return;
            }

            if (sceneEvent.SceneEventType != SceneEventType.SynchronizeComplete)
            {
                return;
            }

            Debug.Log(
                $"[ArenaPlayerSpawner] " +
                $"Late client synchronized | " +
                $"ClientId={sceneEvent.ClientId}"
            );

            SpawnPlayerIfMissingServer(sceneEvent.ClientId);
        }
    }
}