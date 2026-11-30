using System;
using ClientCore.GhApiClient;
using ClientCore.SteamOps;
using ClientCore.UrlSelectors;
using Core.Updater;
using Framework.Core.Now;
using Framework.Http.Dns;
using Framework.Http.HttpTransport;
using Framework.Network.Client.Host;
using Network.Config;

namespace Game
{
	public class RemoteServerAdapter : IServerAdapter, IUpdater
	{
		private static readonly TimeSpan _steamOpsHttpTimeout;

		private readonly ISetNow _setNow;

		private readonly INow _realNow;

		private readonly IUrlSelector _ghUrlSelector;

		private readonly IGhApiClient _ghApiClient;

		private readonly ISteamOpsApiClient _steamOpsApiClient;

		private readonly IHost _userHost;

		private readonly IHost _regionHost;

		private readonly IHost _battleHost;

		private readonly IDns _dns;

		public RemoteServerAdapter(IHttpTransport httpTransport, NetworkConfig networkConfig, ISetNow setNow, INow realNow, GameConfig gameConfig)
		{
		}

		public ServerConnectionContext CreateServerConnection()
		{
			return null;
		}

		public void Update()
		{
		}
	}
}
