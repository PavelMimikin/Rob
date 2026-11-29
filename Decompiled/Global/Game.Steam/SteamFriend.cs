using UnityEngine;

namespace Game.Steam;

public class SteamFriend
{
	public ulong SteamId { get; }

	public string Nickname { get; set; }

	public Texture2D Avatar { get; set; }

	public long PublicId { get; set; }

	public string Region { get; set; }

	public int RealmId { get; set; }

	public SteamFriend(ulong steamId)
	{
	}
}
