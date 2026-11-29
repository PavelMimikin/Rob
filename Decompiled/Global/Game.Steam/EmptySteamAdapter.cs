using System;
using System.Collections.Generic;
using Core.Updater;

namespace Game.Steam;

public class EmptySteamAdapter : ISteamAdapter, IUpdater, IDisposable
{
	public bool Initialized => false;

	public bool HasOverlay => false;

	public bool IsOverlayEnabled => false;

	public string SteamNickname => null;

	public uint SteamAppId => 0u;

	public ulong SteamId => 0uL;

	public string IpCountry => null;

	public bool HasMicroTxnResponse => false;

	public ulong MicroTxnOrderId => 0uL;

	public bool IsMicroTxnAuthorized => false;

	public Dictionary<(string Region, int RealmId), List<SteamFriend>> FriendsByRealm { get; }

	public int FriendsVersion => 0;

	public bool TryInitialize(out string error)
	{
		error = null;
		return false;
	}

	public void DequeueMicroTxnResponse()
	{
	}

	public void SetPublicId(string publicId)
	{
	}

	public void SetRealm(string region, int realmId)
	{
	}

	public void Update()
	{
	}

	public void Dispose()
	{
	}
}
