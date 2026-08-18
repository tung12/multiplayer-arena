using System;
using Unity.Netcode;

namespace Network.Lobby
{
    public struct LobbyPlayerData : INetworkSerializable, IEquatable<LobbyPlayerData>
    {
        public ulong ClientId;
        public bool IsReady;

        public LobbyPlayerData(ulong clientId, bool isReady) : this()
        {
            ClientId = clientId;
            IsReady = isReady;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref ClientId);
            serializer.SerializeValue(ref IsReady);
        }

        public bool Equals(LobbyPlayerData other)
        {
            return ClientId == other.ClientId && IsReady == other.IsReady;
        }
    }
}