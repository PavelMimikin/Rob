using System.Net;
using Analytics.Providers;
using Core;
using Framework.Http.Dns;
using Framework.Http.Ping;
using Framework.Http.Selector;
using Game.Global.Models;
using GameStates;
using Network.Config;
using Network.Connection;

namespace Network
{
	public class RegionConnectUpdater : ConnectUpdater
	{
		private readonly RoomConnectionInfo _userConnectionInfo;

		protected override bool NeedConnectSpecial
		{
			get
			{
				return false;
			}
		}

		public RegionConnectUpdater(ClientHost host, IPeerConnection peerConnection, ConnectionState connectionState, NetworkConfig networkConfig, RoomConnectionInfo connectionInfo, IDns dns, IPing unityPing, ConnectGameLoggerModel connectGameLoggerModel, IScheduler scheduler, ProxyAddressesModel proxyAddressesModel, bool isProxyPreferredByCountry, ISelector<IPAddress> addressSelector, IFluentAnalyticsBatchProvider analyticsBatchProvider, string analyticsSessionId)
			: base(null, null, null, null, null, null, null, null, null, null, false, null, null, null)
		{
		}

		protected override void AuthorizeSucceeded()
		{
		}

		protected override void AuthorizeFailed()
		{
		}
	}
}
