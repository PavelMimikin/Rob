using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.ENetCS.Interop.NativeStructs;
using Framework.ENetCS.Managed;

namespace Framework.ENetCS.Interop
{
	public static class Native
	{
		[Nullable(1)]
		private const string LIB = "enet";

		public const int ENET_PROTOCOL_MINIMUM_CHANNEL_COUNT = 1;

		public const int ENET_PROTOCOL_MAXIMUM_CHANNEL_COUNT = 255;

		public const int ENET_PROTOCOL_MAXIMUM_PEER_ID = 4095;

		public const uint ENET_VERSION = 66322u;

		[PreserveSig]
		public unsafe static extern int enet_address_get_host_ip(ref ENetAddress address, byte* hostIp, UIntPtr ipLength);

		[PreserveSig]
		[NullableContext(1)]
		public static extern void enet_address_set_host_ip_v4(ref ENetAddress address, byte[] ip);

		[PreserveSig]
		[NullableContext(1)]
		public static extern void enet_address_set_host_ip_v6(ref ENetAddress address, byte[] ip);

		[PreserveSig]
		public static extern void enet_deinitialize();

		[PreserveSig]
		public static extern int enet_initialize_with_callbacks(uint version, ref ENetCallbacks inits);

		[PreserveSig]
		public unsafe static extern ENetHost* enet_host_create_v4(ENetAddress* address, UIntPtr peerLimit, UIntPtr channelLimit, uint incomingBandwidth, uint outgoingBandwidth);

		[PreserveSig]
		public unsafe static extern ENetHost* enet_host_create_v6(ENetAddress* address, UIntPtr peerLimit, UIntPtr channelLimit, uint incomingBandwidth, uint outgoingBandwidth);

		[PreserveSig]
		public unsafe static extern void enet_host_destroy(ENetHost* host);

		[PreserveSig]
		public unsafe static extern ENetPeer* enet_host_connect(ENetHost* host, ref ENetAddress address, byte channelCount, uint data);

		[PreserveSig]
		public unsafe static extern int enet_host_check_events(ENetHost* host, out ENetEvent @event);

		[PreserveSig]
		public unsafe static extern int enet_host_service(ENetHost* host, ENetEvent* @event, uint timeout);

		[PreserveSig]
		public unsafe static extern int enet_host_get_last_socket_error(ENetHost* host);

		[PreserveSig]
		public unsafe static extern void enet_host_checksum(ENetHost* host, int enabled);

		[PreserveSig]
		public unsafe static extern void enet_host_compress(ENetHost* host, ENetCompressor* compressor);

		[PreserveSig]
		public unsafe static extern int enet_host_compress_with_range_coder(ENetHost* host);

		[PreserveSig]
		public unsafe static extern uint enet_host_get_mtu(ENetHost* host);

		[PreserveSig]
		public unsafe static extern uint enet_host_get_service_time(ENetHost* host);

		[PreserveSig]
		public unsafe static extern uint enet_host_get_total_queued(ENetHost* host);

		[PreserveSig]
		public unsafe static extern uint enet_host_get_total_sent_data(ENetHost* host);

		[PreserveSig]
		public unsafe static extern uint enet_host_get_total_sent_packets(ENetHost* host);

		[PreserveSig]
		public unsafe static extern uint enet_host_get_total_received_data(ENetHost* host);

		[PreserveSig]
		public unsafe static extern uint enet_host_get_total_received_packets(ENetHost* host);

		[PreserveSig]
		public unsafe static extern UIntPtr enet_host_get_connected_peers(ENetHost* host);

		[PreserveSig]
		public unsafe static extern void enet_host_reset_total_sent_data(ENetHost* host);

		[PreserveSig]
		public unsafe static extern void enet_host_reset_total_sent_packets(ENetHost* host);

		[PreserveSig]
		public unsafe static extern void enet_host_reset_total_received_data(ENetHost* host);

		[PreserveSig]
		public unsafe static extern void enet_host_reset_total_received_packets(ENetHost* host);

		[PreserveSig]
		public unsafe static extern ENetPacket* enet_packet_create(void* data, UIntPtr dataLength, PacketFlags flags);

		[PreserveSig]
		public unsafe static extern void enet_packet_destroy(ENetPacket* packet);

		[PreserveSig]
		public unsafe static extern void enet_peer_throttle_configure(ENetPeer* peer, uint interval, uint acceleration, uint deceleration);

		[PreserveSig]
		public unsafe static extern int enet_peer_send(ENetPeer* peer, byte channelId, ENetPacket* packet);

		[PreserveSig]
		public unsafe static extern void enet_peer_disconnect_now(ENetPeer* peer, uint data);

		[PreserveSig]
		public unsafe static extern void enet_peer_disconnect(ENetPeer* peer, uint data);

		[PreserveSig]
		public unsafe static extern void enet_peer_disconnect_later(ENetPeer* peer, uint data);

		[PreserveSig]
		public unsafe static extern void enet_peer_timeout(ENetPeer* peer, uint timeoutLimit, uint timeoutMinimum, uint timeoutMaximum);

		[PreserveSig]
		public unsafe static extern void enet_peer_ping_interval(ENetPeer* peer, uint pingInterval);
	}
}
