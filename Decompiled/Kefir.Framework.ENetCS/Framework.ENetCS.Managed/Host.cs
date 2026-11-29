using System;
using System.Net;
using System.Net.Sockets;
using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed;

public sealed class Host : IDisposable
{
	private unsafe ENetHost* _host;

	public uint Mtu => 0u;

	public uint ServiceTime => 0u;

	public uint TotalQueued => 0u;

	public uint TotalSentData => 0u;

	public uint TotalSentPackets => 0u;

	public uint TotalReceivedData => 0u;

	public uint TotalReceivedPackets => 0u;

	public uint ConnectedPeers => 0u;

	public int LastSocketError => 0;

	public void ResetTotalSentData()
	{
	}

	public void ResetTotalSentPackets()
	{
	}

	public void ResetTotalReceivedData()
	{
	}

	public void ResetTotalReceivedPackets()
	{
	}

	public void Dispose()
	{
	}

	~Host()
	{
	}

	private static void CheckChannelLimit(int channelLimit)
	{
	}

	private void CheckCreated()
	{
	}

	public void Create(IPEndPoint? endpoint, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth)
	{
	}

	private unsafe static ENetHost* HostCreate(IPEndPoint? endpoint, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth)
	{
		return null;
	}

	private static ENetAddress ToNative(IPEndPoint endpoint)
	{
		return default;
	}

	private void Destroy()
	{
	}

	public int CheckEvents(out Event @event)
	{
		@event = default;
		return 0;
	}

	public Peer Connect(IPEndPoint endpoint, int channelLimit, uint data)
	{
		return default;
	}

	public int Service(int timeout)
	{
		return 0;
	}

	public void Checksum(bool enabled)
	{
	}

	public void CompressWithRangeCoder()
	{
	}

	public void Compress(ENetCompressor compressor)
	{
	}

	public void DoNotCompress()
	{
	}
}
