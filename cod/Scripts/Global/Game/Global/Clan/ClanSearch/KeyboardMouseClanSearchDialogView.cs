using Game.Global.UI;
using UnityEngine;

namespace Game.Global.Clan.ClanSearch
{
	public class KeyboardMouseClanSearchDialogView : ClanSearchDialogView
	{
		[field: Header("KeyboardMouse")]
		[field: SerializeField]
		public InputTextView BackInput { get; private set; }
	}
}
