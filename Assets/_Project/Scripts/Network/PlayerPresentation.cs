using System;
using Unity.Netcode;
using UnityEngine;

namespace Network
{
    public class PlayerPresentation : NetworkBehaviour
    {
        [SerializeField] private Renderer[] _renderers;

        private PlayerNetworkState _state;

        private void Awake()
        {
            _state = GetComponent<PlayerNetworkState>();
        }

        public override void OnNetworkSpawn()
        {
            _state.DeadStateChanged += onDeadStateChanged;

            RefreshDeathVisual(_state.IsDead);
        }

        public override void OnNetworkDespawn()
        {
            _state.DeadStateChanged -= onDeadStateChanged;
        }

        private void onDeadStateChanged(bool previousValue, bool newValue)
        {
            RefreshDeathVisual(newValue);
        }

        private void RefreshDeathVisual(bool isDead)
        {
            foreach (Renderer r in _renderers)
            {
                r.enabled = !isDead;
            }
        }
    }
}