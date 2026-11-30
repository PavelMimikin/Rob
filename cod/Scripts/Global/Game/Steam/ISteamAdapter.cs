using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;

namespace Game.Steam
{
	public interface ISteamAdapter : IUpdater, IDisposable
	{
		bool Initialized { get; }

		bool HasOverlay { get; }

		bool IsOverlayEnabled { get; }

		string SteamNickname { get; }

		uint SteamAppId { get; }

		ulong SteamId { get; }

		string IpCountry { get; }

		bool HasMicroTxnResponse { get; }

		ulong MicroTxnOrderId { get; }

		bool IsMicroTxnAuthorized { get; }

		[TupleElementNames(new string[] { "Region", "RealmId" })]
		Dictionary<ValueTuple<string, int>, List<SteamFriend>> FriendsByRealm { get; }

		int FriendsVersion { get; }

		bool TryInitialize(out string error);

		void DequeueMicroTxnResponse();

		void SetPublicId(string publicId);

		void SetRealm(string region, int realmId);
	}
}
