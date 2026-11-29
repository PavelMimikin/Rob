using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed;

public readonly struct Event(ENetEvent @event)
{
	private readonly ENetEvent _event = default;

	public byte ChannelId => 0;

	public uint Data => 0u;

	public Packet Packet => default;

	public Peer Peer => default;

	public EventType Type => EventType.None;
}
