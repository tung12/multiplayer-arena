using Unity.Netcode;
using UnityEngine;

public class NetworkRoleProbe : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        Debug.Log(
            $"[PLAYER SPAWN] " +
            $"NetworkObjectId={NetworkObjectId} | " +
            $"OwnerClientId={OwnerClientId} | " +
            $"LocalClientId=" +
            $"{NetworkManager.LocalClientId} | " +
            $"IsPlayerObject=" +
            $"{NetworkObject.IsPlayerObject} | " +
            $"IsLocalPlayer={IsLocalPlayer} | " +
            $"IsOwner={IsOwner} | " +
            $"IsServer={IsServer} | " +
            $"IsClient={IsClient}"
        );
    }

    public override void OnNetworkDespawn()
    {
        Debug.Log(
            $"[DESPAWN] {name} | " +
            $"NetworkObjectId={NetworkObjectId}"
        );
    }
}