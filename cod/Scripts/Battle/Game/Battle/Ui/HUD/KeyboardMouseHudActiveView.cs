using UnityEngine;

namespace Game.Battle.Ui.HUD
{
	public class KeyboardMouseHudActiveView : HudActiveView
	{
		[field: SerializeField]
		public Behaviour InventoryAndQuickSlotsSeparator { get; private set; }
	}
}
