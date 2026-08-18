using System;
using UnityEngine;

namespace Network
{
    public class ArenaSpawnPoints : MonoBehaviour
    {
        public static ArenaSpawnPoints Instance { get; private set; }

        [SerializeField] private Transform[] spawnPoints;

        private void Awake()
        {
            Instance = this;
        }

        public bool TryGetSpawnPoint(ulong clientId, out Transform spawnPoint)
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                Debug.LogError("[ArenaSpawnPoints] " + "No spawn points configured.");

                spawnPoint = null;
                return false;
            }

            int index = (int)(clientId % (ulong)spawnPoints.Length);

            spawnPoint = spawnPoints[index];

            return spawnPoint != null;
        }

        public Transform GetSpawnPoint(ulong clientId)
        {
            TryGetSpawnPoint(clientId, out Transform spawnPoint);

            return spawnPoint;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (spawnPoints == null)
                return;

            foreach (
                Transform spawnPoint
                in spawnPoints)
            {
                if (spawnPoint == null)
                    continue;

                Gizmos.DrawWireSphere(
                    spawnPoint.position,
                    0.5f
                );

                Gizmos.DrawLine(
                    spawnPoint.position,
                    spawnPoint.position +
                    spawnPoint.forward * 2f
                );
            }
        }
#endif
    }
}