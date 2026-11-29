using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Steam;
using UnityEngine;

namespace Game.Global;

public class SwitchRealmFriendsTooltipModel
{
	public SteamFriend Friend { get; private set; }

	public List<SteamFriend> Friends { get; private set; }

	public Vector2 TargetTopLeftCorner
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 TargetSize
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int Version { get; private set; }

	public bool IsOpened => false;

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
