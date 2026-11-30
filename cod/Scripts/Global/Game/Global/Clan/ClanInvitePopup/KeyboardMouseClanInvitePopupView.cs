using Game.Global.UI;
using UnityEngine;

namespace Game.Global.Clan.ClanInvitePopup
{
	public class KeyboardMouseClanInvitePopupView : MonoBehaviour
	{
		[field: SerializeField]
		public ClanInvitePopupView Popup { get; private set; }

		[field: SerializeField]
		public InputTextView Confirm { get; private set; }

		[field: SerializeField]
		public InputTextView Decline { get; private set; }
	}
}
