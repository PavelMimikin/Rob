using Framework.ENetCS.Managed;

namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct ENetEvent
	{
		public EventType type;

		public unsafe ENetPeer* peer;

		public byte channelId;

		public uint data;

		public unsafe ENetPacket* packet;
	}
}
