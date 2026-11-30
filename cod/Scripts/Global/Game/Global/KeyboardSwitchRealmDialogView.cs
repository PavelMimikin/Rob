using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Global
{
	public class KeyboardSwitchRealmDialogView : SwitchRealmDialogView
	{
		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public InputTextView InputTextView { get; private set; }
	}
}
