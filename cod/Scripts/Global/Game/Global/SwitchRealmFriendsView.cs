using Game.Global.UI.Friends;
using UI;
using UnityEngine;

namespace Game.Global
{
	public class SwitchRealmFriendsView : MonoBehaviour
	{
		[field: SerializeField]
		public FriendAvatarView[] FriendAvatars { get; private set; }

		[field: SerializeField]
		public PointerButtonView[] FriendButtons { get; private set; }

		[field: Space]
		[field: SerializeField]
		public PointerButtonView MoreButton { get; private set; }

		[field: SerializeField]
		public TextLabel<int> MoreLabel { get; private set; }
	}
}
