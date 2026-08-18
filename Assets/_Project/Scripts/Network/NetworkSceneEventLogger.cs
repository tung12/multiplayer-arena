using Unity.Netcode;
using UnityEngine;

namespace Network
{
    public class NetworkSceneEventLogger : NetworkBehaviour
    {
        public override void OnNetworkSpawn()
        {
            NetworkManager.SceneManager.OnSceneEvent += onSceneEvent;
        }

        public override void OnNetworkDespawn()
        {
            NetworkManager.SceneManager.OnSceneEvent -= onSceneEvent;
        }

        private void onSceneEvent(SceneEvent sceneEvent)
        {
            Debug.Log(
                $"[SCENE EVENT] " +
                $"Type={sceneEvent.SceneEventType} | " +
                $"Client={sceneEvent.ClientId} | " +
                $"Scene={sceneEvent.SceneName}"
            );
        }
    }
}