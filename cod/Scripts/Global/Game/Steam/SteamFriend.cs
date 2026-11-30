using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Steam
{
	public class SteamFriend
	{
		[CompilerGenerated]
		private readonly ulong _003CSteamId_003Ek__BackingField;

		public ulong SteamId
		{
			[CompilerGenerated]
			get
			{
				return _003CSteamId_003Ek__BackingField;
			}
		}

		public string Nickname { get; set; }

		public Texture2D Avatar { get; set; }

		public long PublicId { get; set; }

		public string Region { get; set; }

		public int RealmId { get; set; }

		public SteamFriend(ulong steamId)
		{
		}
	}
}
