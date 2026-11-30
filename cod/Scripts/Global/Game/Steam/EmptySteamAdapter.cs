using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;

namespace Game.Steam
{
	public class EmptySteamAdapter : ISteamAdapter, IUpdater, IDisposable
	{
		[TupleElementNames(new string[] { "Region", "RealmId" })]
		[CompilerGenerated]
		private readonly Dictionary<ValueTuple<string, int>, List<SteamFriend>> _003CFriendsByRealm_003Ek__BackingField;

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
			[CompilerGenerated]
			get
			{
				return _003CFriendsByRealm_003Ek__BackingField;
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
	}
}
