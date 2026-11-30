using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Steam
{
	public class SteamModel
	{
		public readonly Queue<SteamTransactionResponse> MicroTxnResponses;

		public readonly List<SteamFriend> Friends;

		[TupleElementNames(new string[] { "Region", "RealmId" })]
		public readonly Dictionary<ValueTuple<string, int>, List<SteamFriend>> FriendsByRealm;

		public bool Initialized { get; set; }

		public bool HasOverlay { get; set; }

		public string SteamNickname { get; set; }

		public uint AppId { get; set; }

		public ulong SteamId { get; set; }

		public string IpCountry { get; set; }

		public int FriendsVersion { get; set; }
	}
}
