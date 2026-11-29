using System;
using System.Net;
using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed;

public unsafe readonly struct Peer(ENetPeer* peer) : IEquatable<Peer>
{
	private unsafe readonly ENetPeer* _peer = null;

	public uint ConnectId => 0u;

	public uint Mtu => 0u;

	public uint RoundTripTime
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public uint LastRoundTripTime
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public uint LowestRoundTripTime
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public uint PacketsLost => 0u;

	public uint PacketLoss => 0u;

	public uint PacketsSent => 0u;

	public uint IncomingDataTotal => 0u;

	public uint OutgoingDataTotal => 0u;

	public unsafe ENetPeer* NativeData => null;

	public PeerState State => PeerState.Disconnected;

	public IntPtr UserData
	{
		get
		{
			return (IntPtr)0;
		}
		set
		{
		}
	}

	public IPEndPoint GetRemoteEndPoint()
	{
		return null;
	}

	private void CheckCreated()
	{
	}

	public void ConfigureThrottle(uint interval, uint acceleration, uint deceleration)
	{
	}

	public void SetTimeout(uint timeoutLimit, uint timeoutMinimum, uint timeoutMaximum)
	{
	}

	public void SetPingInterval(uint pingInterval)
	{
	}

	public void Disconnect(uint data)
	{
	}

	public void DisconnectLater(uint data)
	{
	}

	public void DisconnectNow(uint data)
	{
	}

	public bool Send(byte channelId, ReadOnlySpan<byte> data, PacketFlags flags)
	{
		return false;
	}

	public bool Equals(Peer other)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
