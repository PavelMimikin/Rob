using System.Runtime.CompilerServices;
using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed
{
	[IsReadOnly]
	public struct Event
	{
		private readonly ENetEvent _event;

		public byte ChannelId
		{
			get
			{
				return 0;
			}
		}

		public uint Data
		{
			get
			{
				return 0u;
			}
		}

		public Packet Packet
		{
			get
			{
				return default(Packet);
			}
		}

		public Peer Peer
		{
			get
			{
				return default(Peer);
			}
		}

		public EventType Type
		{
			get
			{
				return EventType.None;
			}
		}

		public Event(ENetEvent @event)
		{
			_event = default(ENetEvent);
		}
	}
}
