using System.Linq;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Services.Relay.Models;

namespace ObakeDuty.Network.Relay
{
    public static class RelayUtils
    {
        
        public static void ConfigureTransportServer(UnityTransport transport, Allocation alloc)
        {
            var epInfo = alloc.ServerEndpoints.First(e => e.ConnectionType == "dtls");
            var endpoint = NetworkEndpoint.Parse(epInfo.Host, (ushort)epInfo.Port);

            var allocationId = RelayAllocationId.FromByteArray(alloc.AllocationIdBytes);
            var conn = RelayConnectionData.FromByteArray(alloc.ConnectionData);
            var key  = RelayHMACKey.FromByteArray(alloc.Key);

            var relayData = new RelayServerData(
                ref endpoint, (ushort)epInfo.Port,
                ref allocationId,
                ref conn,
                ref conn,     // host = self
                ref key,
                true,         // DTLS
                false
            );

            transport.SetRelayServerData(relayData);
        }

        public static void ConfigureTransportClient(UnityTransport transport, JoinAllocation join)
        {
            var epInfo = join.ServerEndpoints.First(e => e.ConnectionType == "dtls");
            var endpoint = NetworkEndpoint.Parse(epInfo.Host, (ushort)epInfo.Port);

            var allocationId = RelayAllocationId.FromByteArray(join.AllocationIdBytes);
            var conn         = RelayConnectionData.FromByteArray(join.ConnectionData);
            var hostConn     = RelayConnectionData.FromByteArray(join.HostConnectionData);
            var key          = RelayHMACKey.FromByteArray(join.Key);

            var relayData = new RelayServerData(
                ref endpoint, (ushort)epInfo.Port,
                ref allocationId,
                ref conn,
                ref hostConn,
                ref key,
                true,
                true
            );

            transport.SetRelayServerData(relayData);
        }
    }
}