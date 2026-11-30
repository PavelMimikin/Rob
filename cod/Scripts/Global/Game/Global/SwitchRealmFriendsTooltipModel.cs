using System.Collections.Generic;
using Game.Steam;
using UnityEngine;

namespace Game.Global
{
	public class SwitchRealmFriendsTooltipModel
	{
		public SteamFriend Friend { get; private set; }

		public List<SteamFriend> Friends { get; private set; }

		public Vector2 TargetTopLeftCorner { get; private set; }

		public Vector2 TargetSize { get; private set; }

		public int Version { get; private set; }

		public bool IsOpened
		{
			get
			{
				return false;
			}
		}

		public void OpenFriend(SteamFriend friend, Vector2 targetTopLeftCorner, Vector2 targetSize)
		{
		}

		public void OpenFriends(List<SteamFriend> friends, Vector2 targetTopLeftCorner, Vector2 targetSize)
		{
		}

		public void Clear()
		{
		}

		private void Set(SteamFriend friend, List<SteamFriend> friends, Vector2 targetTopLeftCorner, Vector2 targetSize)
		{
		}
	}
}
