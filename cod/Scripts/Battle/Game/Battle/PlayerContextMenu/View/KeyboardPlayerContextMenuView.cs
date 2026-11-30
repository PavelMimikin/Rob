using Game.Global.UI;
using UnityEngine;

namespace Game.Battle.PlayerContextMenu.View
{
	public class KeyboardPlayerContextMenuView : PlayerContextMenuView
	{
		[field: SerializeField]
		public InputTextView[] InputTextViews { get; private set; }
	}
}
