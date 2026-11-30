using Game.Global.UI.Friends;
using TMPro;
using UnityEngine;

namespace Game.Global
{
	public class SwitchRealmFriendsTooltipLineView : MonoBehaviour
	{
		[field: SerializeField]
		public FriendAvatarView FriendAvatarView { get; private set; }

		[field: SerializeField]
		public TMP_Text NicknameLabel { get; private set; }
	}
}
