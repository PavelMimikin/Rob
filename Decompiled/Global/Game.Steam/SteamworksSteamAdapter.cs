using System;
using System.Collections.Generic;
using System.Text;
using AOT;
using Core.Updater;
using Game.Global.Steam.Friends;
using Game.Global.Steam.Transactions;
using Steamworks;

namespace Game.Steam;

public class SteamworksSteamAdapter : ISteamAdapter, IUpdater, IDisposable
{
	private readonly SteamModel _model;

	private readonly SteamFriendsProvider _friendsProvider;

	private readonly SteamTransactionsProvider _transactionsProvider;

	private Callback<GameOverlayActivated_t> _gameOverlayActivated;

	private SteamAPIWarningMessageHook_t _warningMessageHook;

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

	public Dictionary<(string Region, int RealmId), List<SteamFriend>> FriendsByRealm => null;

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

	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	private static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
	{
	}

	private void OnGameOverlayActivated(GameOverlayActivated_t pCallback)
	{
	}
}
