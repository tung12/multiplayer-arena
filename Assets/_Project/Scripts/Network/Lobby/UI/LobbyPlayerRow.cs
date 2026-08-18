using TMPro;
using UnityEngine;

namespace Network.Lobby.UI
{
    public class LobbyPlayerRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _playerText;

        [SerializeField] private TMP_Text _localTagText;

        [SerializeField] private TMP_Text _readyText;

        public ulong ClientId { get; private set; }

        public void Bind(LobbyPlayerData playerData, ulong localClientId)
        {
            ClientId = playerData.ClientId;
            _playerText.text =
                $"Client {playerData.ClientId}";

            _localTagText.text =
                playerData.ClientId ==
                localClientId
                    ? "YOU"
                    : "";

            _readyText.text =
                playerData.IsReady
                    ? "READY"
                    : "NOT READY";
        }
    }
}