using Unity.Netcode;
using UnityEngine;

namespace Network.Bootstrap
{
    [RequireComponent(typeof(NetworkManager))]
    [RequireComponent(typeof(NetworkSceneFlow))]
    public class NetworkSessionLauncher : MonoBehaviour
    {
        private NetworkManager _networkManager;
        private NetworkSceneFlow _networkSceneFlow;

        private bool _loadLobbyWhenServerStarts;

        private void Awake()
        {
            _networkManager = GetComponent<NetworkManager>();
            _networkSceneFlow = GetComponent<NetworkSceneFlow>();

            if (_networkManager == null)
            {
                Debug.LogError("NetworkManager component not found on the GameObject.");
            }

            if (_networkSceneFlow == null)
            {
                Debug.LogError("NetworkSceneFlow component not found on the GameObject.");
            }
        }

        private void OnEnable()
        {
            _networkManager.OnServerStarted += HandleServerStarted;
        }

        private void OnDisable()
        {
            if (_networkManager != null)
            {
                _networkManager.OnServerStarted -= HandleServerStarted;
            }
        }

        public void StartHost()
        {
            if (_networkManager.IsListening)
            {
                return;
            }

            Debug.Log("[NetworkSessionLauncher] Starting host...");

            _loadLobbyWhenServerStarts = true;

            var started = _networkManager.StartHost();
            if (!started)
            {
                _loadLobbyWhenServerStarts = false;

                Debug.LogError("[NetworkSessionLauncher] Failed to start host.");
            }
        }

        public void StartClient()
        {
            if (_networkManager.IsListening)
            {
                return;
            }

            Debug.Log("[NetworkSessionLauncher] Starting client...");

            var started = _networkManager.StartClient();
            if (!started)
            {
                Debug.LogError("[NetworkSessionLauncher] Failed to start client.");
            }
        }
        
        private void HandleServerStarted()
        {
            Debug.Log("[NetworkSessionLauncher] Server started.");
            if (!_loadLobbyWhenServerStarts)
            {
                return;
            }
            
            _loadLobbyWhenServerStarts = false;
            _networkSceneFlow.LoadLobby();
        }
    }
}