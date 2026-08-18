using Unity.Netcode;
using UnityEngine;

namespace Network
{
    public class NetworkSceneController : MonoBehaviour
    {
        public void LoadLobby()
        {
            loadNetworkScene("Lobby");
        }

        public void LoadArena()
        {
            loadNetworkScene("Arena");
        }

        public void LoadResult()
        {
            loadNetworkScene("Result");
        }

        private void loadNetworkScene(string sceneName)
        {
            NetworkManager networkManager = NetworkManager.Singleton;

            if (networkManager == null)
            {
                Debug.LogError("NetworkManager not found");
                return;
            }

            if (!networkManager.IsServer)
            {
                Debug.LogWarning(
                    $"Only the server can load scenes. Current role: {(networkManager.IsClient ? "Client" : "Unknown")}");
                return;
            }

            networkManager.SceneManager.LoadScene(sceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
        }
    }
}