using Game.Global.UI;
using Game.Global.UI.Friends;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Party.Dialog
{
	public class PartyFriendLineView : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text _nickname;

		[field: SerializeField]
		public FriendAvatarView FriendAvatarView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView InviteButtonView { get; private set; }

		[field: SerializeField]
		public LoadingView InviteLoadingView { get; private set; }

		public void SetNickname(string nickname)
		{
		}
	}
}
