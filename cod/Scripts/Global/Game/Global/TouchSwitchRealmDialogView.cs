using UI;
using UnityEngine;

namespace Game.Global
{
	public class TouchSwitchRealmDialogView : SwitchRealmDialogView
	{
		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }
	}
}
