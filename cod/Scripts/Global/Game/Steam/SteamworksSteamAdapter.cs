using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using AOT;
using Core.Updater;
using Game.Global.Steam.Friends;
using Game.Global.Steam.Transactions;
using Steamworks;

namespace Game.Steam
{
	public class SteamworksSteamAdapter : ISteamAdapter, IUpdater, IDisposable
	{
		private readonly SteamModel _model;

		private readonly SteamFriendsProvider _friendsProvider;

		private readonly SteamTransactionsProvider _transactionsProvider;

		private Callback<GameOverlayActivated_t> _gameOverlayActivated;

		private SteamAPIWarningMessageHook_t _warningMessageHook;

		public bool Initialized
		{
			get
			{
				return false;
			}
		}

		public bool HasOverlay
		{
			get
			{
				return false;
			}
		}

		public bool IsOverlayEnabled
		{
			get
			{
				return false;
			}
		}

		public string SteamNickname
		{
			get
			{
				return null;
			}
		}

		public uint SteamAppId
		{
			get
			{
				return 0u;
			}
		}

		public ulong SteamId
		{
			get
			{
				return 0uL;
			}
		}

		public string IpCountry
		{
			get
			{
				return null;
			}
		}

		public bool HasMicroTxnResponse
		{
			get
			{
				return false;
			}
		}

		public ulong MicroTxnOrderId
		{
			get
			{
				return 0uL;
			}
		}

		public bool IsMicroTxnAuthorized
		{
			get
			{
				return false;
			}
		}

		[TupleElementNames(new string[] { "Region", "RealmId" })]
		public Dictionary<ValueTuple<string, int>, List<SteamFriend>> FriendsByRealm
		{
			get
			{
				return null;
			}
		}

		public int FriendsVersion
		{
			get
			{
				return 0;
			}
		}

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
}
