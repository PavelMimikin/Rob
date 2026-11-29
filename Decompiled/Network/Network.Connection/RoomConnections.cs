using System;
using Core.Updater;
using Framework.Core.Now;
using Framework.Network.Client.Host;
using Framework.Network.Client.NetworkPeer;
using Framework.Network.Client.NetworkProtocol;
using Framework.Value.Format;
using GameStates;
using Network.Config;
using Network.Connections;

namespace Network.Connection;

public class RoomConnections : IRoomConnections, IUpdater
{
	public IRoomConnection User { get; }

	public IRoomConnection RegionUser { get; }

	public IRoomConnection Battle { get; }

	public RoomConnections(IHost userHost, IHost regionHost, IHost battleHost, INow now, NetworkConfig config, ConnectionState connectionState)
	{
	}

	private INetworkPeer BuildPeer(IHost host, INetworkProtocol networkProtocol, IFormat format, INow now, TimeSpan timeout)
	{
		return null;
	}

	public void Update()
	{
	}
}
