using Game.Global.UI;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class KeyboardClanDialogView : ClanDialogView
	{
		[field: SerializeField]
		public InputTextView InputTextView { get; private set; }
	}
}
