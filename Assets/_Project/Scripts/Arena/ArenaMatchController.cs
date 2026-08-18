using System;
using _Project.Scripts.Arena.Data;
using Network;
using Unity.Netcode;
using UnityEngine;

namespace _Project.Scripts.Arena
{
    [RequireComponent(typeof(NetworkObject))]
    public class ArenaMatchController : NetworkBehaviour
    {
        private NetworkVariable<ArenaMatchState> _matchState = new(ArenaMatchState.WaitingForSceneCompletion,
            NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public event Action<ArenaMatchState, ArenaMatchState> MatchStateChanged;
        public ArenaMatchState MatchState => _matchState.Value;
        private NetworkSceneFlow _sceneFlow;

        public override void OnNetworkSpawn()
        {
            _matchState.OnValueChanged += HandleMatchStateChanged;
            _sceneFlow = NetworkManager.GetComponent<NetworkSceneFlow>();

            if (_sceneFlow == null)
            {
                Debug.LogError(
                    "[Arena] NetworkSceneFlow " +
                    "not found."
                );

                return;
            }

            if (IsServer)
            {
                _sceneFlow.SceneLoadCompleted += HandleSceneLoadCompleted;

                CheckAlreadyCompletedLoad();
            }

            Debug.Log(
                $"[Arena] Spawned | " +
                $"IsServer={IsServer} | " +
                $"State={_matchState.Value}"
            );

            MatchStateChanged?.Invoke(_matchState.Value, _matchState.Value);
        }

        public override void OnNetworkDespawn()
        {
            _matchState.OnValueChanged -= HandleMatchStateChanged;

            if (_sceneFlow != null && IsServer)
            {
                _sceneFlow.SceneLoadCompleted -= HandleSceneLoadCompleted;
            }
        }

        private void HandleSceneLoadCompleted(SceneEvent sceneEvent)
        {
            if (!IsServer)
            {
                return;
            }

            if (sceneEvent.SceneName != SceneNames.Arena)
            {
                return;
            }

            int timeOutCount = sceneEvent.ClientsThatTimedOut?.Count ?? 0;
            int completedCount = sceneEvent.ClientsThatCompleted?.Count ?? 0;

            Debug.Log(
                $"[Arena] Scene load completed | " +
                $"Completed={completedCount} | " +
                $"TimedOut={timeOutCount}"
            );

            if (timeOutCount > 0)
            {
                _matchState.Value = ArenaMatchState.SceneLoadFailed;
                return;
            }

            _matchState.Value = ArenaMatchState.SceneReady;
        }

        private void CheckAlreadyCompletedLoad()
        {
            if (!IsServer)
            {
                return;
            }

            if (_sceneFlow.HasSuccessfullyCompletedLoad(SceneNames.Arena))
            {
                _matchState.Value = ArenaMatchState.SceneReady;
                return;
            }

            if (_sceneFlow.LastCompletedSceneName == SceneNames.Arena && _sceneFlow.LastLoadHadTimeouts)
            {
                _matchState.Value = ArenaMatchState.SceneLoadFailed;
            }
        }

        private void HandleMatchStateChanged(ArenaMatchState previous, ArenaMatchState current)
        {
            Debug.Log(
                $"[Arena] Match state changed | " +
                $"From={previous} | " +
                $"To={current}"
            );

            MatchStateChanged?.Invoke(previous, current);
        }
    }
}