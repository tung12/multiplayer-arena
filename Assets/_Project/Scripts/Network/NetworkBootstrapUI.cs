using Unity.Netcode;
using UnityEngine;

public class NetworkBootstrapUI : MonoBehaviour
{
    private void OnGUI()
    {
        if (NetworkManager.Singleton == null)
            return;

        if (NetworkManager.Singleton.IsListening)
            return;

        GUILayout.BeginArea(new Rect(10, 10, 200, 200));

        if (GUILayout.Button("Start Host"))
        {
            NetworkManager.Singleton.StartHost();
        }

        if (GUILayout.Button("Start Client"))
        {
            NetworkManager.Singleton.StartClient();
        }

        if (GUILayout.Button("Start Server"))
        {
            NetworkManager.Singleton.StartServer();
        }

        GUILayout.EndArea();
    }
}