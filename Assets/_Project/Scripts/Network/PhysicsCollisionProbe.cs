using Unity.Netcode;
using UnityEngine;

public class PhysicsCollisionProbe : NetworkBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(
            $"[COLLISION] " +
            $"{name} hit {collision.gameObject.name} | " +
            $"IsServer={IsServer} | " +
            $"IsClient={IsClient}"
        );

        if (!IsServer)
            return;

        if (!collision.gameObject
                .CompareTag("Player"))
        {
            return;
        }

        PlayerNetworkState state =
            collision.gameObject
                .GetComponent<PlayerNetworkState>();

        if (state == null)
            return;

        state.ApplyDamageServer(20);

        PlayImpactRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void PlayImpactRpc()
    {
        // VFX
        // SFX
    }
}