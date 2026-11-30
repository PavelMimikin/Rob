using UI;
using UnityEngine;

namespace Game.Global.UI.SideMenu.Dialog.View
{
	public class KeyboardSideMenuDialogView : SideMenuDialogView
	{
		[field: SerializeField]
		public ClickButtonView FeedbackButton { get; private set; }
	}
}
