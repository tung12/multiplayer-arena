using System;
using System.Collections;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Network
{
    [RequireComponent(typeof(PlayerNetworkState))]
    [RequireComponent(typeof(PlayerNetworkMovement))]
    [RequireComponent(typeof(NetworkTransform))]
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerRespawnController : NetworkBehaviour
    {
        [SerializeField] private float respawnDelay = 3f;

        private PlayerNetworkState _state;
        private PlayerNetworkMovement _movement;
        private NetworkTransform _transform;
        private Rigidbody _rigidbody;

        private Coroutine _respawnCoroutine;

        private void Awake()
        {
            _state = GetComponent<PlayerNetworkState>();
            _movement = GetComponent<PlayerNetworkMovement>();
            _transform = GetComponent<NetworkTransform>();
            _rigidbody = GetComponent<Rigidbody>();
        }

        public override void OnNetworkSpawn()
        {
            _state.DeadStateChanged += onDeadStateChanged;
        }

        public override void OnNetworkDespawn()
        {
            _state.DeadStateChanged -= onDeadStateChanged;
        }

        private void onDeadStateChanged(bool previousValue, bool newValue)
        {
            if (!IsServer)
            {
                return;
            }

            if (!newValue)
            {
                return;
            }

            if (_respawnCoroutine != null)
            {
                return;
            }

            _respawnCoroutine = StartCoroutine(respawnAfterDelay());
        }

        private IEnumerator respawnAfterDelay()
        {
            _movement.SetServerMovementEnabled(
                false
            );

            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;

            yield return new WaitForSeconds(respawnDelay);

            Transform spawnPoint = ArenaSpawnPoints.Instance.GetSpawnPoint(OwnerClientId);
            if (spawnPoint == null)
            {
                _respawnCoroutine = null;
                yield break;
            }

            _rigidbody.position = spawnPoint.position;
            _rigidbody.rotation = spawnPoint.rotation;

            _transform.Teleport(spawnPoint.position, spawnPoint.rotation, transform.localScale);

            _state.ResetForRespawnServer();
            _movement.SetServerMovementEnabled(true);

            _respawnCoroutine = null;

            Debug.Log(
                $"[RESPAWN] Player={OwnerClientId} | " +
                $"Position={spawnPoint.position} | " +
                $"Rotation={spawnPoint.rotation}"
            );
        }
    }
}