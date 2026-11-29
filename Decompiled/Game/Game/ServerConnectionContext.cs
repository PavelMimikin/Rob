using System;
using System.Runtime.CompilerServices;
using System.Text;
using ClientCore.GhApiClient;
using ClientCore.SteamOps;
using ClientCore.UrlSelectors;
using Framework.Http.Dns;
using Framework.Network.Client.Host;

namespace Game;

public record ServerConnectionContext(IGhApiClient GhApiClient, IUrlSelector UrlSelector, ISteamOpsApiClient SteamOpsApiClient, IHost UserHost, IHost RegionHost, IHost BattleHost, IDns Dns)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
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

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(ServerConnectionContext? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ServerConnectionContext(ServerConnectionContext original)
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
