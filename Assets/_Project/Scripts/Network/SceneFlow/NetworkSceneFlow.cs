using System;
using Network;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NetworkManager))]
public class NetworkSceneFlow : MonoBehaviour
{
    public event Action<SceneEvent> SceneEventReceived;

    public event Action<SceneEvent> SceneLoadCompleted;

    public string LastCompletedSceneName { get; private set; } = string.Empty;

    public bool LastLoadHadTimeouts { get; private set; }

    private NetworkManager _networkManager;

    private bool _sceneEventsBound;

    private void Awake()
    {
        _networkManager = GetComponent<NetworkManager>();
    }

    private void OnEnable()
    {
        _networkManager.OnServerStarted += BindSceneEvents;
        _networkManager.OnClientStarted += BindSceneEvents;
    }

    private void OnDisable()
    {
        _networkManager.OnServerStarted -= BindSceneEvents;
        _networkManager.OnClientStarted -= BindSceneEvents;

        UnbindSceneEvents();
    }

    private void BindSceneEvents()
    {
        if (_sceneEventsBound)
            return;

        if (_networkManager.SceneManager == null)
        {
            return;
        }

        _networkManager.SceneManager.OnSceneEvent += HandleSceneEvent;

        _sceneEventsBound = true;

        Debug.Log(
            "[NetworkSceneFlow] " +
            "Scene events bound."
        );
    }

    private void UnbindSceneEvents()
    {
        if (!_sceneEventsBound)
            return;

        if (_networkManager.SceneManager
            != null)
        {
            _networkManager.SceneManager.OnSceneEvent -= HandleSceneEvent;
        }

        _sceneEventsBound = false;
    }

    public bool LoadLobby()
    {
        return TryLoadSingleScene(SceneNames.Lobby);
    }

    public bool LoadArena()
    {
        return TryLoadSingleScene(
            SceneNames.Arena
        );
    }

    public bool LoadResult()
    {
        return TryLoadSingleScene(
            SceneNames.Result
        );
    }

    public bool HasSuccessfullyCompletedLoad(string sceneName)
    {
        return LastCompletedSceneName == sceneName && !LastLoadHadTimeouts;
    }

    private bool TryLoadSingleScene(string sceneName)
    {
        if (_networkManager == null)
        {
            Debug.LogError(
                "[NetworkSceneFlow] " +
                "NetworkManager missing."
            );

            return false;
        }

        if (!_networkManager.IsListening)
        {
            Debug.LogWarning(
                "[NetworkSceneFlow] " +
                "Network is not running."
            );

            return false;
        }

        if (!_networkManager.IsServer)
        {
            Debug.LogWarning(
                "[NetworkSceneFlow] " +
                "Only server can load " +
                "network scenes."
            );

            return false;
        }

        if (_networkManager.SceneManager == null)
        {
            Debug.LogError(
                "[NetworkSceneFlow] " +
                "NetworkSceneManager " +
                "is unavailable."
            );

            return false;
        }

        SceneEventProgressStatus status =
            _networkManager
                .SceneManager
                .LoadScene(
                    sceneName,
                    LoadSceneMode.Single
                );

        if (status !=
            SceneEventProgressStatus.Started)
        {
            Debug.LogError(
                $"[NetworkSceneFlow] " +
                $"Failed to load " +
                $"{sceneName}. " +
                $"Status={status}"
            );

            return false;
        }

        Debug.Log(
            $"[NetworkSceneFlow] " +
            $"Loading {sceneName}..."
        );

        return true;
    }

    private void HandleSceneEvent(
        SceneEvent sceneEvent)
    {
        SceneEventReceived?.Invoke(
            sceneEvent
        );

        if (sceneEvent.SceneEventType != SceneEventType.LoadEventCompleted)
        {
            return;
        }

        LastCompletedSceneName = sceneEvent.SceneName;

        LastLoadHadTimeouts =
            sceneEvent.ClientsThatTimedOut
            != null &&
            sceneEvent.ClientsThatTimedOut
                .Count > 0;

        Debug.Log(
            $"[NetworkSceneFlow] " +
            $"LoadEventCompleted | " +
            $"Scene={sceneEvent.SceneName} | " +
            $"Completed=" +
            $"{sceneEvent.ClientsThatCompleted?.Count ?? 0} | " +
            $"TimedOut=" +
            $"{sceneEvent.ClientsThatTimedOut?.Count ?? 0}"
        );

        SceneLoadCompleted?.Invoke(sceneEvent);
    }
}