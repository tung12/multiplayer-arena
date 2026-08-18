using System;
using _Project.Scripts.Arena.Data;
using TMPro;
using Unity.Netcode;
using UnityEngine;

namespace _Project.Scripts.Arena.UI
{
    public class ArenaStatusUI : MonoBehaviour
    {
        [SerializeField] private ArenaMatchController _arena;
        [SerializeField] private TMP_Text _roleText;
        [SerializeField] private TMP_Text _stateText;

        private void OnEnable()
        {
            if (_arena != null)
            {
                _arena.MatchStateChanged += HandleMatchStateChanged;
            }
        }

        private void Start()
        {
            Refresh();
        }

        private void OnDisable()
        {
            if (_arena != null)
            {
                _arena.MatchStateChanged -= HandleMatchStateChanged;
            }
        }

        private void Refresh()
        {
            if (_arena == null)
            {
                _stateText.text = "Arena controller missing.";
                return;
            }

            NetworkManager networkManager = NetworkManager.Singleton;
            if (networkManager == null)
            {
                _roleText.text = "NO NETWORK";
                return;
            }

            if (networkManager.IsHost)
            {
                _roleText.text =
                    $"HOST | ClientId " +
                    $"{networkManager.LocalClientId}";
            }
            else if (networkManager.IsServer)
            {
                _roleText.text =
                    $"SERVER";
            }
            else
            {
                _roleText.text =
                    $"CLIENT | ClientId " +
                    $"{networkManager.LocalClientId}";
            }

            _stateText.text = _arena.MatchState switch
            {
                ArenaMatchState.WaitingForSceneCompletion => "Waiting for all clients...",
                ArenaMatchState.SceneReady => "Scene ready.",
                ArenaMatchState.SceneLoadFailed => "Scene load failed.",
                _ => _stateText.text
            };
        }

        private void HandleMatchStateChanged(
            ArenaMatchState previousState,
            ArenaMatchState newState)
        {
            Refresh();
        }
    }
}