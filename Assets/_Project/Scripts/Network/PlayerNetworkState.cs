using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetworkState : NetworkBehaviour
{
    public const int MaxHealth = 100;

    private NetworkVariable<int> _health =
        new(
            MaxHealth,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private NetworkVariable<bool> _ready =
        new(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private NetworkVariable<bool> _isDead =
        new(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public int Health => _health.Value;
    public bool IsReady => _ready.Value;
    public bool IsDead => _isDead.Value;

    public event Action<int, int> HealthChanged;
    public event Action<bool, bool> DeadStateChanged;

    public override void OnNetworkSpawn()
    {
        _health.OnValueChanged += OnHealthChanged;
        _isDead.OnValueChanged += OnDeadChanged;

        Debug.Log(
            $"[PLAYER STATE] " +
            $"Owner={OwnerClientId} | " +
            $"Health={Health} | " +
            $"IsDead={IsDead}"
        );
    }

    public override void OnNetworkDespawn()
    {
        _health.OnValueChanged -= OnHealthChanged;
        _isDead.OnValueChanged -= OnDeadChanged;
    }

    public void ToggleReadyServer()
    {
        if (!IsServer)
            return;

        if (_isDead.Value)
            return;

        _ready.Value = !_ready.Value;
    }

    public void ApplyDamageServer(int damage)
    {
        if (!IsServer)
            return;

        if (_isDead.Value)
            return;

        if (damage <= 0)
            return;

        _health.Value =
            Mathf.Max(
                0,
                _health.Value - damage
            );

        Debug.Log(
            $"[DAMAGE] Player={OwnerClientId} | " +
            $"Damage={damage} | " +
            $"Health={_health.Value}"
        );

        if (_health.Value == 0)
        {
            _isDead.Value = true;

            Debug.Log(
                $"[DEATH] Player={OwnerClientId} | " +
                $"Health={_health.Value} | " +
                $"IsDead={_isDead.Value}"
            );
        }
    }

    public void ResetForRespawnServer()
    {
        if (!IsServer)
            return;

        _health.Value = MaxHealth;
        _isDead.Value = false;
    }

    private void OnHealthChanged(
        int previousValue,
        int newValue)
    {
        Debug.Log(
            $"[HEALTH] Player={OwnerClientId} | " +
            $"{previousValue} -> {newValue}"
        );

        HealthChanged?.Invoke(
            previousValue,
            newValue
        );
    }

    private void OnDeadChanged(
        bool previousValue,
        bool newValue)
    {
        Debug.Log(
            $"[DEATH STATE] Player={OwnerClientId} | " +
            $"{previousValue} -> {newValue}"
        );

        DeadStateChanged?.Invoke(
            previousValue,
            newValue
        );
    }
}