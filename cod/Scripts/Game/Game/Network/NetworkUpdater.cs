using System.Net;
using ClientCore.GhApiClient;
using ClientCore.UrlSelectors;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Framework.Http.Dns;
using Framework.Http.Ping;
using Framework.Http.Selector;
using Game.Global;
using Game.Global.Analytics;
using Game.Global.Localization;
using Game.Global.Models;
using Game.Start;
using Models.Data;
using Models.Data.RealmInfo;
using Network;
using Network.Config;
using Network.Connection;
using Network.Connections;

namespace Game.Network
{
	public class NetworkUpdater : IUpdater
	{
		private const string _proxyPreferredCountry = "RU";

		private readonly IUpdater[] _updaters;

		public NetworkUpdater(GameModel gameModel, UserClientData userData, RegionUserClientData regionUserData, RealmInfoData realmInfoData, RealmInfoSourceModel realmInfoSourceModel, NetworkConfig networkConfig, IRoomConnections roomConnections, ClientHost userHost, ClientHost regionUserHost, ClientHost battleHost, IGhApiClient ghApiClient, IUrlSelector ghUrlSelector, INow now, ConnectGameLoggerModel connectGameLoggerModel, IDns dns, IPing ping, ISelector<IPAddress> addressSelector, GameErrorHandler gameErrorHandler, GameConfig gameConfig, AnalyticsGlobalModel analyticsGlobalModel, IScheduler scheduler, ProxyAddressesModel proxyAddressesModel, BuiltInLocalization builtInLocalization)
		{
		}

		public void Update()
		{
		}
	}
}
