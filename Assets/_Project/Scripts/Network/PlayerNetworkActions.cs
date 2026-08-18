using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerNetworkActions : NetworkBehaviour
{
    private PlayerNetworkState _state;

    private void Awake()
    {
        _state = GetComponent<PlayerNetworkState>();
    }

    private void Update()
    {
        if (!IsOwner)
        {
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ToggleReadyRpc();
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            requestTestDamageRpc();
        }
    }

    [Rpc(
        SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner
    )]
    private void ToggleReadyRpc(
        RpcParams rpcParams = default)
    {
        ulong senderClientId =
            rpcParams.Receive.SenderClientId;

        if (senderClientId != OwnerClientId)
            return;

        _state.ToggleReadyServer();

        Debug.Log(
            $"[SERVER RPC] " +
            $"Sender={senderClientId} | " +
            $"ObjectOwner={OwnerClientId} | " +
            $"NewReadyState={_state.IsReady}"
        );
    }

    [Rpc(
        SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner
    )]
    private void requestTestDamageRpc(RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
        {
            return;
        }

        if (_state.IsDead)
        {
            return;
        }

        _state.ApplyDamageServer(25);
    }
}