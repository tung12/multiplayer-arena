using System;
using Unity.Netcode;
using UnityEngine;

namespace Network.Bootstrap
{
    public class BootstrapDebugUI : MonoBehaviour
    {
        private NetworkSessionLauncher _networkSessionLauncher;

        private void Start()
        {
            NetworkManager networkManager = NetworkManager.Singleton;
            if (networkManager == null)
            {
                Debug.LogError(
                    "[BootstrapDebugUI] " +
                    "NetworkManager not found."
                );
                return;
            }

            _networkSessionLauncher = networkManager.GetComponent<NetworkSessionLauncher>();
            if (_networkSessionLauncher != null)
            {
                return;
            }

            Debug.LogError(
                "[BootstrapDebugUI] " +
                "NetworkSessionLauncher not found."
            );
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(
                new Rect(
                    20,
                    20,
                    260,
                    300
                )
            );

            GUILayout.Label(
                "<b>Multiplayer Arena</b>",
                new GUIStyle(GUI.skin.label)
                {
                    richText = true,
                    fontSize = 20
                }
            );

            GUILayout.Space(10);

            if (_networkSessionLauncher == null)
            {
                GUILayout.Label(
                    "Network launcher not found."
                );

                GUILayout.EndArea();
                return;
            }

            if (NetworkManager.Singleton.IsListening)
            {
                GUILayout.Label(
                    "Network is already running..."
                );

                GUILayout.EndArea();
                return;
            }

            if (GUILayout.Button(
                    "Start Host",
                    GUILayout.Height(40)))
            {
                _networkSessionLauncher.StartHost();
            }

            GUILayout.Space(5);

            if (GUILayout.Button(
                    "Start Client",
                    GUILayout.Height(40)))
            {
                _networkSessionLauncher.StartClient();
            }

            GUILayout.EndArea();
        }
    }
}