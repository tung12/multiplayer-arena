using System;
using Unity.Netcode;
using UnityEngine;

namespace Network.MDebug
{
    [RequireComponent(typeof(NetworkManager))]
    public class NetworkSceneEventLogger : MonoBehaviour
    {
        private NetworkManager _networkManager;

        private void Awake()
        {
            _networkManager = GetComponent<NetworkManager>();
        }

        private void OnEnable()
        {
            _networkManager.OnServerStarted += handleNetworkStarted;
            _networkManager.OnClientStarted += handleNetworkStarted;
        }

        private void OnDisable()
        {
            if (_networkManager == null)
            {
                return;
            }

            _networkManager.OnServerStarted -= handleNetworkStarted;
            _networkManager.OnClientStarted -= handleNetworkStarted;

            if (_networkManager.SceneManager != null)
            {
                _networkManager.SceneManager.OnSceneEvent -= handleSceneEvent;
            }
        }

        private void handleNetworkStarted()
        {
            if (_networkManager == null)
            {
                return;
            }

            _networkManager.SceneManager.OnSceneEvent -= handleSceneEvent;
            _networkManager.SceneManager.OnSceneEvent += handleSceneEvent;
        }

        private void handleSceneEvent(SceneEvent sceneEvent)
        {
            Debug.Log(
                "[SCENE EVENT] " +
                $"Type={sceneEvent.SceneEventType} | " +
                $"Scene={sceneEvent.SceneName} | " +
                $"ClientId={sceneEvent.ClientId}"
            );
        }
    }
}