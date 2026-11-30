using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Framework.Core.Now;
using Framework.Network.Client.Host;
using Framework.Network.Client.NetworkPeer;
using Framework.Network.Client.NetworkProtocol;
using Framework.Value.Format;
using GameStates;
using Network.Config;
using Network.Connections;

namespace Network.Connection
{
	public class RoomConnections : IRoomConnections, IUpdater
	{
		[CompilerGenerated]
		private readonly IRoomConnection _003CUser_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRoomConnection _003CRegionUser_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRoomConnection _003CBattle_003Ek__BackingField;

		public IRoomConnection User
		{
			[CompilerGenerated]
			get
			{
				return _003CUser_003Ek__BackingField;
			}
		}

		public IRoomConnection RegionUser
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionUser_003Ek__BackingField;
			}
		}

		public IRoomConnection Battle
		{
			[CompilerGenerated]
			get
			{
				return _003CBattle_003Ek__BackingField;
			}
		}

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
}
