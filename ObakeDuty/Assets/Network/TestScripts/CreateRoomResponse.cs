namespace ObakeDuty.Network
{
    [System.Serializable]
    public class CreateRoomResponse
    {
        public bool ok;
        public string err;
        public string roomId;
        public int pid;
        public string joinCode;
    }
}