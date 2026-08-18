namespace Network.Lobby
{
    public enum LobbyMatchState : byte
    {
        WaitingForPlayers = 0,
        WaitingForReady = 1,
        ReadyToStart = 2,
        LoadingArena = 3
    }
}