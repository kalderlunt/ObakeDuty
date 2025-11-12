namespace ObakeDuty.Network.Shared
{
    /// <summary>
    /// Serializable class to hold player information for network transmission.
    /// </summary>
    
    [System.Serializable]
    public class PlayerData
    {
        public string username { get; private set; }
        public ulong clientId { get; private set; }
        public string colorHex { get; private set; }
        
        public PlayerData(string username, ulong clientId, string colorHex)
        {
            this.username = username;
            this.clientId = clientId;
            this.colorHex = colorHex;
        }
    }
}