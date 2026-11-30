using UnityEngine;
using Utils.UiState;

namespace Game.Global.SettingsDialog.Views
{
	public class KeyboardMouseSettingsView : SettingsDialogView
	{
		[field: SerializeField]
		public KeyboardMouseSettingsGraphicsTabView GraphicsTab { get; private set; }

		[field: SerializeField]
		public StateGroup HelicopterTooltipStateGroup { get; private set; }

		[field: SerializeField]
		public GameObject HelicopterAdvancedTooltip { get; private set; }
	}
}
