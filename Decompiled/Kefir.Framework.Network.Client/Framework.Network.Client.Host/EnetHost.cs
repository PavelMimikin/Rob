using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using Framework.Core.Now;
using Framework.ENetCS.Managed;
using Framework.Network.Client.TransportPeer;
using Framework.Network.Command;
using Framework.Network.CommandQueue;
using Framework.Network.Compression;

namespace Framework.Network.Client.Host;

public class EnetHost : IHost, IBackgroundThreadHost
{
	private sealed record StopCommand : ICommand, IDisposable
	{
		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		private readonly EnetHost _host;

		public StopCommand(EnetHost host)
		{
		}

		public void Execute(long ts)
		{
		}

		public void Dispose()
		{
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		public bool Equals(StopCommand? other)
		{
			return false;
		}

		[CompilerGenerated]
		private StopCommand(StopCommand original)
		{
		}
	}

	private readonly HostPacket _stoppedPacket;

	private Framework.ENetCS.Managed.Host? _host;

	private Thread? _thread;

	private bool _isBackgroundThreadRunning;

	private readonly ConcurrentQueue<HostPacket> _incomingPackets;

	private readonly CommandQueue<ICommand> _commands;

	private readonly int _maxConnections;

	private readonly int _updateTime;

	private readonly int _timeoutMinimum;

	private readonly int _timeoutMaximum;

	private readonly int _throttleInterval;

	private readonly int _pingInterval;

	private readonly bool _isChecksumEnabled;

	private readonly Framework.Network.Compression.Compression _compression;

	private readonly bool _isStatisticEnabled;

	private readonly int _statisticUpdateTime;

	private readonly INow _now;

	private readonly Dictionary<Peer, IBackgroundThreadPeer> _peers;

	public EnetHost(int maxConnections, int updateTime, int timeoutMinimum, int timeoutMaximum, int throttleInterval, int pingInterval, bool isChecksumEnabled, Framework.Network.Compression.Compression compression, bool isStatisticEnabled, int statisticUpdateTime, INow now)
	{
	}

	public ITransportPeer Create()
	{
		return null;
	}

	public bool Start(AddressFamily addressFamily)
	{
		return false;
	}

	public void Stop()
	{
	}

	public bool TryGetPacket(out HostPacket packet)
	{
		packet = null;
		return false;
	}

	void IBackgroundThreadHost.Connect(IBackgroundThreadPeer peer, IPAddress address, int port, int startRtt, long ts)
	{
	}

	void IBackgroundThreadHost.DisconnectNow(IBackgroundThreadPeer peer, Peer enetPeer, int reason, long ts)
	{
	}

	private void BackgroundThread()
	{
	}

	private void EnqueueDisconnectAll(long ts)
	{
	}

	private void Close(long ts, HostPacket packet)
	{
	}

	private void ConnectMessage(Event message, long ts)
	{
	}

	private void DisconnectMessage(Event message, long ts)
	{
	}

	private void ReceiveMessage(Event message, long ts)
	{
	}

	private void EnqueueIncoming(HostPacket packet)
	{
	}

	private void EnqueueOutgoing(ICommand command)
	{
	}
}
