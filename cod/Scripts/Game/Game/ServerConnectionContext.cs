using System;
using System.Runtime.CompilerServices;
using System.Text;
using ClientCore.GhApiClient;
using ClientCore.SteamOps;
using ClientCore.UrlSelectors;
using Framework.Http.Dns;
using Framework.Network.Client.Host;

namespace Game
{
	public class ServerConnectionContext : IEquatable<ServerConnectionContext>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IGhApiClient GhApiClient { get; set; }

		public IUrlSelector UrlSelector { get; set; }

		public ISteamOpsApiClient SteamOpsApiClient { get; set; }

		public IHost UserHost { get; set; }

		public IHost RegionHost { get; set; }

		public IHost BattleHost { get; set; }

		public IDns Dns { get; set; }

		public ServerConnectionContext(IGhApiClient GhApiClient, IUrlSelector UrlSelector, ISteamOpsApiClient SteamOpsApiClient, IHost UserHost, IHost RegionHost, IHost BattleHost, IDns Dns)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ServerConnectionContext left, ServerConnectionContext right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ServerConnectionContext left, ServerConnectionContext right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ServerConnectionContext other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ServerConnectionContext([System.Runtime.CompilerServices.Nullable(1)] ServerConnectionContext original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IGhApiClient GhApiClient, out IUrlSelector UrlSelector, out ISteamOpsApiClient SteamOpsApiClient, out IHost UserHost, out IHost RegionHost, out IHost BattleHost, out IDns Dns)
		{
			GhApiClient = null;
			UrlSelector = null;
			SteamOpsApiClient = null;
			UserHost = null;
			RegionHost = null;
			BattleHost = null;
			Dns = null;
		}
	}
}
