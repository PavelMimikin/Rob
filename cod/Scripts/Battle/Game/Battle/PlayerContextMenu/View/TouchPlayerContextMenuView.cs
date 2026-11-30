using UI;
using UnityEngine;

namespace Game.Battle.PlayerContextMenu.View
{
	public class TouchPlayerContextMenuView : PlayerContextMenuView
	{
		[field: SerializeField]
		public ClickButtonView ExitButton { get; private set; }
	}
}
